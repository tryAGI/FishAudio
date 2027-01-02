
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: normal
    /// </summary>
    public enum GetWalletApiCreditResponseBalanceStatus
    {
        /// <summary>
        ///
        /// </summary>
        Empty,
        /// <summary>
        ///
        /// </summary>
        Low,
        /// <summary>
        ///
        /// </summary>
        Normal,
        /// <summary>
        ///
        /// </summary>
        Zero,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetWalletApiCreditResponseBalanceStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetWalletApiCreditResponseBalanceStatus value)
        {
            return value switch
            {
                GetWalletApiCreditResponseBalanceStatus.Empty => "empty",
                GetWalletApiCreditResponseBalanceStatus.Low => "low",
                GetWalletApiCreditResponseBalanceStatus.Normal => "normal",
                GetWalletApiCreditResponseBalanceStatus.Zero => "zero",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetWalletApiCreditResponseBalanceStatus? ToEnum(string value)
        {
            return value switch
            {
                "empty" => GetWalletApiCreditResponseBalanceStatus.Empty,
                "low" => GetWalletApiCreditResponseBalanceStatus.Low,
                "normal" => GetWalletApiCreditResponseBalanceStatus.Normal,
                "zero" => GetWalletApiCreditResponseBalanceStatus.Zero,
                _ => null,
            };
        }
    }
}