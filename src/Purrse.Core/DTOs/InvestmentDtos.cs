namespace Purrse.Core.DTOs;

public record InvestmentHoldingResponse(
    Guid Id,
    string Symbol,
    string SecurityName,
    decimal Shares,
    decimal CostBasis,
    decimal CurrentPrice,
    decimal MarketValue,
    decimal GainLoss,
    decimal GainLossPercent,
    DateTime AsOfDate
);

public record InvestmentPerformanceResponse(
    decimal TotalMarketValue,
    decimal TotalCostBasis,
    decimal TotalGainLoss,
    decimal TotalGainLossPercent,
    List<InvestmentHoldingResponse> Holdings
);

public record CreateInvestmentHoldingRequest(
    string Symbol,
    string SecurityName,
    string? SecurityType,
    decimal Shares,
    decimal CostBasis,
    decimal? CurrentPrice
);

public record UpdateInvestmentHoldingRequest(
    decimal Shares,
    decimal CostBasis,
    decimal? CurrentPrice
);

public record UpdateSecurityPriceRequest(
    decimal Price
);
