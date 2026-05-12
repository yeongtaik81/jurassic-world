namespace DinoFrontierRanch.Farm
{
    public struct OperationResult
    {
        public bool Success;
        public string Message;

        public static OperationResult Ok()
        {
            OperationResult result;
            result.Success = true;
            result.Message = string.Empty;
            return result;
        }

        public static OperationResult Fail(string message)
        {
            OperationResult result;
            result.Success = false;
            result.Message = message;
            return result;
        }
    }
}
