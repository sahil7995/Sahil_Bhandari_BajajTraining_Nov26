using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class OrderDetailsService(ICommonRepository<OrderDetail> repository) : CommonService<OrderDetail>(repository);
