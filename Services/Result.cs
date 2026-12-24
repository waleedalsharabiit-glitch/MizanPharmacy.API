public class Result<T>
{
    public bool IsSuccess{get;set;}
    public string ErrorMessage{get;set;}
    public T?Data{get;set;}

    public static Result<T> Fail(string message)
    =>new Result<T>{IsSuccess=false,ErrorMessage=message};


    public static Result<T> Success(T data)
    =>new Result<T>{IsSuccess=true,Data=data};
    
}