using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class SellersService(ICommonRepository<Seller> repository) : CommonService<Seller>(repository);
