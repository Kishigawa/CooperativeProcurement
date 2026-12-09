using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.WebAPI.Requests;

public sealed record UpdateStatusRequest(OrderStatus Status);
