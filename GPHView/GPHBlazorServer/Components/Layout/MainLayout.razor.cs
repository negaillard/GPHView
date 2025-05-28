using GPHBlazorServer.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Threading.Tasks;

namespace GPHBlazorServer.Components.Layout
{
	public partial class MainLayout : LayoutComponentBase
	{
		[Inject] private AuthService AuthService { get; set; }

		private bool _initialized = false;

		protected override async Task OnAfterRenderAsync(bool firstRender)
		{
			if (firstRender && !_initialized)
			{
				_initialized = true;
				await AuthService.InitializeAsync();
				StateHasChanged(); // если нужно обновить UI после загрузки токена
			}
		}
	}
}
