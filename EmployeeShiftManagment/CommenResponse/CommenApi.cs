namespace EmployeeShiftManagment.CommenResponse
{
    public class CommenApi<T>
    {
        public string StatusCode { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public CommenApi(string status, string message, T data)
        {
            StatusCode = status;
            Message = message;
            Data = data;
        }

    }
}
