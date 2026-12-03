using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class SuppliersService(ICommonRepository<Supplier> repository) : CommonService<Supplier>(repository);
