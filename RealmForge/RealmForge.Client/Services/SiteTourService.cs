namespace RealmForge.Client.Services
{
	///	<summary>
	///	The guided tour of the whole site: whether it is running. The Home starts it, the layout hosts it (it walks from
	///	page to page, so it cannot live in a page).
	///	</summary>
	public class SiteTourService
	{
		//	Whether the tour is open
		public bool Open { get; private set; }

		//	Raised when it opens or closes
		public event Action? Changed;

		///	<summary>Opens the tour.</summary>
		public void Start() => Set(true);

		///	<summary>Closes the tour.</summary>
		public void Close() => Set(false);

		private void Set(bool open)
		{
			if (Open == open)
			{
				return;
			}
			Open = open;
			Changed?.Invoke();
		}
	}
}
