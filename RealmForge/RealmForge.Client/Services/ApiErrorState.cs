namespace RealmForge.Client.Services
{
	///	<summary>
	///	Kind of API failure shown by the layout banner.
	///	</summary>
	public enum ApiErrorKind
	{
		Unreachable = 1,
		Forbidden = 2,
		Unauthorized = 5,
		Validation = 3,
		Server = 4,
		EmailNotConfirmed = 6,
		NotAvailable = 7,
		AccountNeeded = 8
	}

	///	<summary>
	///	Holds the last API error so the layout can show it, instead of pages silently rendering empty lists.
	///	</summary>
	public class ApiErrorState
	{
		//	The error shown now; null for none
		public ApiErrorKind? Current { get; private set; }

		//	Raised when the error changes
		public event Action? OnChange;

		///	<summary>Shows an error.</summary>
		public void Report(ApiErrorKind kind)
		{
			Current = kind;
			OnChange?.Invoke();
		}

		///	<summary>Hides the error.</summary>
		public void Clear()
		{
			if (Current is null)
			{
				return;
			}

			Current = null;
			OnChange?.Invoke();
		}
	}
}
