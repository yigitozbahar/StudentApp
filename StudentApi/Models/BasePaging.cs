namespace StudentApi.Models
{
    public class BasePagingResponse<T> : BaseResponse<T>
    {
        public int TotalCount { get; set; }
    }

    public class BaseResponse<T> : BaseResponse
    {
        public T Data { get; set; }
    }

    public class BaseResponse
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
    }
}
