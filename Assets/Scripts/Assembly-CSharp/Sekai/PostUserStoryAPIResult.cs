namespace Sekai
{
	public sealed class PostUserStoryAPIResult
	{
		public enum ResultType
		{
			Success,
			InvalidTerm,
			UndefinedError
		}

		public ResultType Result { get; }

		public PostUserStoryAPIResult(APIResult apiResult)
		{
			
		}

		
	}
}
