using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RedCorp.GPUI.Editor
{
    public sealed class GPUISkinStudioTreeModel
    {
        private readonly List<TreeViewItemData<GPUISkinStudioNode>> rootItems = new List<TreeViewItemData<GPUISkinStudioNode>>();
        private readonly Dictionary<int, GPUISkinStudioNode> nodesById = new Dictionary<int, GPUISkinStudioNode>();
        private int nextId;

        public List<TreeViewItemData<GPUISkinStudioNode>> RootItems => rootItems;
        public IReadOnlyDictionary<int, GPUISkinStudioNode> NodesById => nodesById;

        public static GPUISkinStudioTreeModel Build(GPUISkinStudioAssetIndex index, string search)
        {
            GPUISkinStudioTreeModel model = new GPUISkinStudioTreeModel();
            model.BuildInternal(index, search);
            return model;
        }

        public bool TryGetNode(int id, out GPUISkinStudioNode node)
        {
            return nodesById.TryGetValue(id, out node);
        }

        public GPUISkinStudioNode FindAsset(Object asset)
        {
            if (asset == null)
                return null;

            foreach (GPUISkinStudioNode node in nodesById.Values)
            {
                if (node.Asset == asset || node.Palette != null && node.Palette.Palette == asset)
                    return node;
            }

            return null;
        }

        private void BuildInternal(GPUISkinStudioAssetIndex index, string search)
        {
            rootItems.Clear();
            nodesById.Clear();
            nextId = 1;

            string filter = string.IsNullOrWhiteSpace(search) ? string.Empty : search.Trim();
            if (index == null)
                return;

            IReadOnlyList<GPUISkinStudioAssetIndex.PaletteRecord> palettes = index.Palettes;
            for (int i = 0; i < palettes.Count; i++)
            {
                if (TryBuildPalette(palettes[i], filter, out TreeViewItemData<GPUISkinStudioNode> item))
                    rootItems.Add(item);
            }
        }

        private bool TryBuildPalette(GPUISkinStudioAssetIndex.PaletteRecord palette, string filter, out TreeViewItemData<GPUISkinStudioNode> item)
        {
            bool paletteMatches = Matches(palette.DisplayName, filter);
            List<TreeViewItemData<GPUISkinStudioNode>> groupItems = new List<TreeViewItemData<GPUISkinStudioNode>>();

            GPUISkinStudioAssetKind[] kinds = GPUISkinStudioAssetIndex.CreatableKinds;
            for (int i = 0; i < kinds.Length; i++)
            {
                palette.Groups.TryGetValue(kinds[i], out List<GPUISkinStudioAssetIndex.AssetRecord> assets);
                if (TryBuildGroup(palette, kinds[i], assets, filter, paletteMatches, out TreeViewItemData<GPUISkinStudioNode> groupItem))
                    groupItems.Add(groupItem);
            }

            if (!paletteMatches && groupItems.Count == 0)
            {
                item = default;
                return false;
            }

            GPUISkinStudioNode node = CreateNode(palette.DisplayName, GPUISkinStudioNodeType.Palette, GPUISkinStudioAssetKind.Palette, palette, default, palette.Folder);
            item = new TreeViewItemData<GPUISkinStudioNode>(node.Id, node, groupItems);
            return true;
        }

        private bool TryBuildGroup(
            GPUISkinStudioAssetIndex.PaletteRecord palette,
            GPUISkinStudioAssetKind kind,
            List<GPUISkinStudioAssetIndex.AssetRecord> assets,
            string filter,
            bool paletteMatches,
            out TreeViewItemData<GPUISkinStudioNode> item)
        {
            string groupName = GPUISkinStudioAssetIndex.GetGroupName(kind);
            bool groupMatches = paletteMatches || Matches(groupName, filter);
            List<TreeViewItemData<GPUISkinStudioNode>> assetItems = new List<TreeViewItemData<GPUISkinStudioNode>>();

            if (assets != null)
            {
                for (int i = 0; i < assets.Count; i++)
                {
                    GPUISkinStudioAssetIndex.AssetRecord asset = assets[i];
                    string displayName = asset.IsDirectReference ? asset.Asset.name + " *" : asset.Asset.name;
                    if (!groupMatches && !Matches(displayName, filter))
                        continue;

                    GPUISkinStudioNode assetNode = CreateNode(displayName, GPUISkinStudioNodeType.Asset, asset.Kind, palette, asset, System.IO.Path.GetDirectoryName(asset.Path).Replace('\\', '/'));
                    assetItems.Add(new TreeViewItemData<GPUISkinStudioNode>(assetNode.Id, assetNode));
                }
            }

            if (!groupMatches && assetItems.Count == 0)
            {
                item = default;
                return false;
            }

            GPUISkinStudioNode groupNode = CreateNode(groupName, GPUISkinStudioNodeType.Group, kind, palette, default, GPUISkinStudioAssetCreator.GroupFolder(palette.Folder, kind));
            item = new TreeViewItemData<GPUISkinStudioNode>(groupNode.Id, groupNode, assetItems);
            return true;
        }

        private GPUISkinStudioNode CreateNode(
            string displayName,
            GPUISkinStudioNodeType type,
            GPUISkinStudioAssetKind kind,
            GPUISkinStudioAssetIndex.PaletteRecord palette,
            GPUISkinStudioAssetIndex.AssetRecord asset,
            string folder)
        {
            int id = nextId++;
            GPUISkinStudioNode node = new GPUISkinStudioNode(id, displayName, type, kind, palette, asset, folder);
            nodesById.Add(id, node);
            return node;
        }

        private static bool Matches(string value, string filter)
        {
            return string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(value) && value.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}
