using ScaleCart.Models.DTOs.Currencies;

namespace ScaleCart.Web.Services;

public interface ICurrencyContext
{
    /// <summary>3-letter ISO code of the user's selected display currency.</summary>
    string CurrentCode { get; }

    /// <summary>Symbol for the selected display currency.</summary>
    string CurrentSymbol { get; }

    /// <summary>FX rate of 1 base currency unit → selected currency.</summary>
    decimal CurrentRate { get; }

    Task EnsureLoadedAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CurrencyDto>> GetActiveCurrenciesAsync(CancellationToken cancellationToken = default);

    /// <summary>Convert an amount that is stored in the base currency to the user's selected currency.</summary>
    decimal ConvertFromBase(decimal baseAmount);

    /// <summary>Format an amount (already in base currency) as a localized string with the active currency symbol.</summary>
    string FormatFromBase(decimal baseAmount);

    /// <summary>Format an amount already in the selected currency.</summary>
    string Format(decimal amount);

    /// <summary>Persist a new active currency code (cookie).</summary>
    void SetCurrent(string code);
}
