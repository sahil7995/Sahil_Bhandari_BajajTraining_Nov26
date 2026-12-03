using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class OrdersService(ICommonRepository<Order> repository) : CommonService<Order>(repository);
