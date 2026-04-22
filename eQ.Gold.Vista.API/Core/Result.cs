using static System.Runtime.InteropServices.JavaScript.JSType;

namespace eQ.Gold.Vista.API.Core
{
    /// <summary>
    /// Result definition.
    /// </summary>
    public class Result<T>
    {
        private Result(bool isSuccess, Error error)
        {
            if (isSuccess && error != Error.None || !isSuccess && error == Error.None)
            {
                throw new ArgumentException("Invalid error", nameof(error));
            }
            IsSuccess = isSuccess;
            Error = error;
        }

        private Result(bool isSuccess, Error error, T? record)
        {
            if (isSuccess && error != Error.None || !isSuccess && error == Error.None)
            {
                throw new ArgumentException("Invalid error", nameof(error));
            }
            IsSuccess = isSuccess;
            Error = error;
            Record = record;
        }

        public bool IsSuccess { get; }

        public bool IsFailure => !IsSuccess;

        public T? Record { get; }

        public Error Error { get; }

        public static Result<T> Success(T record) => new(true, Error.None, record);

        public static Result<T> Failure(Error error) => new(false, error);
    }
    /// <summary>
    /// Error action.
    /// </summary>
    /// <param name="Code">Code parameter.</param>
    /// <param name="Description">Description parameter.</param>
    /// <returns>Action result.</returns>

    public sealed record Error(string Code, string Description)
    {
        public static readonly Error None = new(string.Empty, string.Empty);
    }
    /// <summary>
    /// DataErrors definition.
    /// </summary>


    public static class DataErrors
    {
        public static readonly Error AlreadyExits = new Error("AlreadyExits", "Record already exists");

        public static readonly Error NotAdded = new Error("NotAdded", "Record is not added");

        public static readonly Error Missing = new Error("Missing", "Record is not found");
    }
}
