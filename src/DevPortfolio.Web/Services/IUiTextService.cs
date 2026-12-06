namespace DevPortfolio.Web.Services;

public interface IUiTextService
{
    string CurrentLanguage { get; }
    bool IsThai { get; }
    string Get(string key);
    string this[string key] { get; }
}
