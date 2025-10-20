using Microsoft.JSInterop;

namespace ControleFinanceiro.App.Services
{
    public class JSService(IJSRuntime jsRuntime)
    {
        private readonly IJSRuntime _jsRuntime = jsRuntime;

        public async Task ShowAlert(string title, string text, string icon)
        {
            await _jsRuntime.InvokeVoidAsync("showSweetAlert", title, text, icon);
        }

        public async Task ShowAlertWithRedirect(string title, string text, string icon, string redirectUrl)
        {
            await _jsRuntime.InvokeVoidAsync("showSweetAlertWithRedirect", title, text, icon, redirectUrl);
        }

        public async Task<bool> ShowAlertConfirm(string title, string text, string? icon = null)
        {
            return await _jsRuntime.InvokeAsync<bool>("showSweetConfirm", title, text, icon ?? "warning");
        }

        public async Task BaixarPdfAsync(byte[] pdfBytes, string nomeArquivo)
        {
            var base64Pdf = Convert.ToBase64String(pdfBytes);
            var url = $"data:application/pdf;base64,{base64Pdf}";
            await _jsRuntime.InvokeVoidAsync("blazorDownloadFile", url, nomeArquivo);
        }

        public async Task InvokeVoidAsync(string method, params object[] args)
        {
            await _jsRuntime.InvokeVoidAsync(method, args);
        }

        public async Task ScrollToTable(string elementId)
        {
            await _jsRuntime.InvokeVoidAsync("scrollToElement", elementId);
        }
    }
}