namespace RedCorp.GPUI
{
    public interface IGPUIBackHandler
    {
        bool CanHandleBack { get; }
        bool HandleBack();
    }
}
