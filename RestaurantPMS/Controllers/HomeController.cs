using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using Microsoft.Extensions.Hosting;
using Newtonsoft.Json.Linq;
using RestaurantPMS.Models;
using RestaurantPMS.Service;
using System;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;


namespace RestaurantPMS.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly ApplicationDbContext _context;
        private readonly int _pageSize = 5;
        private readonly int pageSize = 5;


        public HomeController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            _context = context;
        }
        public IActionResult Index(int pageIndex = 1, string? search = null, int? Id_Table = null)
        {

            if (signInManager.IsSignedIn(User))
            {


            }
            else { return RedirectToAction("Login", "Account"); }


            var today = DateTime.Today;

            IQueryable<Producto> query = _context.Producto;
            IQueryable<Product> query2 = _context.Products;



            if (pageIndex < 1) pageIndex = 1;

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (decimal)pageSize);

            var Products = query2
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var Producto = query.ToList();

            var orders = _context.Orders

                .Include(o => o.Table)
                .ToList();
            // Mesas reales desde la BD
            var tables = _context.Table
                .Select(t => new TableStatusDto
                {
                    TableId = t.Id,
                    Number = t.Number,
                    IsOccupied = t.IsOccupied
                })
                .ToList();

            // Métricas
            var model = new DashboardDto
            {
                Producto = Producto,
                Products = Products,
                Orders = orders,
                OrdersToday = orders.Count(o => o.CreatAt.Date == today),
                PendingOrders = orders.Count(o => o.State == "Pendiente"),
                OccupiedTables = orders.Where(o => o.State != "Completada")
                                       .Select(o => o.TableId).Distinct().Count(),
                IncomeToday = orders.Where(o => o.CreatAt.Date == today && o.State == "Completada")
                                    .Sum(op => op.Product.UnidPrice * Convert.ToInt32(op.Quantity)),
                LowStock = _context.Producto.Count(p => p.StockActual <= p.StokMin),
                Tables = tables
            };


            //  ViewBag.Orders = orders;
            ViewData["PageIndex"] = pageIndex;
            ViewData["TotalPages"] = totalPages;
            ViewData["Search"] = search ?? "";


            //  DateTime.Now



            // return View();
            return View(model);
        }



        /*
                public IActionResult Index(int pageIndex,  string? search, int? Id_Table)
                {
                    // pageIndex = ViewData["PageIndex"] != null ? (int)ViewData["PageIndex"] : 1;

                    if (signInManager.IsSignedIn(User))
                    {


                    }else { return RedirectToAction("Login", "Account"); }

                    IQueryable<Product> query = _context.Products;
                 ///   IQueryable<Order> queryOrder = _context.Orders;
                    // search funtionality
                    if (search != null  )
                    {
                        query = query.Where(s => s.Category.Contains(search));// agregamos una consulta de resultados
                    }


                    // Pagination functionality
                    if (pageIndex < 1)
                    {
                        pageIndex = 1;
                    }

                    decimal count = query.Count(); // total del numero de paginas
                    int totalPages = (int)Math.Ceiling(count / pageSize);
                    query = query.Skip((pageIndex - 1) * pageSize).Take(pageSize);

                    var products = query.ToList();
                    //          var orders = _context.Orders
                    //      .Include(o => o.OrderProducts) // <-- Esto es importante
                    ////  .Where(o => o.Product.Any()) // Solo órdenes con al menos un producto

                    //      .ToList();


                    ViewData["PageIndex"] = pageIndex;
                    ViewData["TotalPages"] = totalPages;

                    ViewData["Search"] = search ?? "";

                   //return RedirectToAction("ggg", "Products");

                    return View(products);
                }
               */

        public IActionResult Bill()
        {

            if (signInManager.IsSignedIn(User))
            {


            }
            else { return RedirectToAction("Login", "Account"); }

            return View();

        }


        public IActionResult Menues()
        {

            if (signInManager.IsSignedIn(User))
            {

            }
            else { return RedirectToAction("Login", "Account"); }

           var menu= _context.Products.OrderByDescending(o=>o.Id).ToList().Take(6);



            ViewBag.Menu = menu;

            return View();

        }

        [HttpPost]
        public async Task <IActionResult> Menues(MenuItemDto model)
        {
            var menu = _context.Products.OrderByDescending(o => o.Id).ToList().Take(6);



            ViewBag.Menu = menu;
            if (!ModelState.IsValid)
            {
                // Vuelve a mostrar el formulario con errores
                return View(model);
            }

            var product = new Product
            {
                // Id lo maneja la BD si es identity
                Name = model.Name,
                Category = model.Category,
                UnidPrice = model.UnidPrice,
                Stock = model.Stock,
                Description = model.Description,
                CreatedAt = DateTime.Now
            };

            _context.Products.Add(product);      // INSERT
            await _context.SaveChangesAsync();   // GUARDA

            TempData["Success"] = "Producto agregado correctamente al menú.";
            return RedirectToAction("menues", "Home");

        }



        public IActionResult GetTables()
        {

            if (signInManager.IsSignedIn(User))
            {


            }
            else { return RedirectToAction("Login", "Account"); }



            var tables = _context.Table.ToList();


            ViewBag.Table = tables;



            return View();

        }
        public IActionResult Cocina()
        {

            if (signInManager.IsSignedIn(User))
            {


            }
            else { return RedirectToAction("Login", "Account"); }

            return View();

        }

        public IActionResult CreateMenuItem( )
        {
            return RedirectToAction("menues", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> CreateMenuItem(MenuItemDto model)
        {
            if (!ModelState.IsValid)
            {
                // Vuelve a mostrar el formulario con errores
                return View(model);
            }

            var product = new Product
            {
                // Id lo maneja la BD si es identity
                Name = model.Name,
                Category = model.Category,
                UnidPrice = model.UnidPrice,
                Stock = model.Stock,
                Description = model.Description,
                CreatedAt = DateTime.Now
            };

            _context.Products.Add(product);      // INSERT
            await _context.SaveChangesAsync();   // GUARDA

            TempData["Success"] = "Producto agregado correctamente al menú.";
            return RedirectToAction("menues", "Home");
        }

        public IActionResult DeleteTable(TableDto tableDto)
        {
            if (signInManager.IsSignedIn(User))
            {
            }
            else { return RedirectToAction("GetTables", "Home"); }

            var table = _context.Table.FirstOrDefault(t => t.Id == tableDto.Id);
            if (table != null)
            {
                _context.Table.Remove(table);
                _context.SaveChanges();
                TempData["Success"] = "Mesa eliminada correctamente.";
            }
            else
            {
                TempData["Error"] = "Mesa no encontrada." + tableDto.Id;
            }
            return RedirectToAction("GetTables", "Home");
        }
        
        
        public  IActionResult UpdateT()
        {
            return RedirectToAction("GetTables", "Home");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateT(TableDto tableDto)
        {
            if (signInManager.IsSignedIn(User))
            {
            }
            else { return RedirectToAction("GetTables", "Home"); 
            }
            var table = await _context.Table.FindAsync(tableDto.Id);

            if (table == null) { TempData["Error"] = "Datos incompletos." + tableDto.Id; return RedirectToAction("GetTables", "Home"); } 

             table.Capacity = tableDto.Capacity;
            table.Status = tableDto.Status;
            table.IsOccupied = tableDto.IsOccupied;

            // Validar estado
            if (tableDto.Status == "Ocupada")
            {
                table.IsOccupied = false;
            }
            else
            {
                table.IsOccupied = true;
            }




            //var tabl = _context.Orders.FirstOrDefault(p => p.TableId == tableDto.Id);
            //if (tabl != null)
            //{
            //    tabl.State = tableDto.Status;
            //    tabl.C = false;
            //    _context.Table.Update(tabl);
            //}





            TempData["Success"] = "Datos actualizado correctamente.";
            await _context.SaveChangesAsync();

            return RedirectToAction("GetTables", "Home");
        }



        public IActionResult CreateTable(TableDto tableDto)
        {


            if (signInManager.IsSignedIn(User))
            {
            } else { return RedirectToAction("GetTables", "Home"); }


            bool exist = true;
            string reserved = "Reservada";

            if (tableDto.Status == null || tableDto.Number == null ||  tableDto.Capacity <= 0 || tableDto.Number == "" )
            {

                TempData["Error"] = "Faltan datos obligatorios.";
                return RedirectToAction("GetTables", "Home");
            }
            Table produts = new Table();

            if (tableDto.Status == "Disponible" || tableDto.Status == "Reservada")
            {
                if(tableDto.Status == "Reservada")
                reserved = tableDto.Status;
                else reserved = tableDto.Status;

            }
            else exist = false;


            produts = new Table()
                {
                    Capacity = tableDto.Capacity,
                    Number = "Mesa "+tableDto.Number,
                    Status = reserved,
           
                    IsOccupied = exist
            };
                TempData["Success"] = "se agrego correctamente.";
     
            // save thje new producto in the database
          

           _context.Table.Add(produts); //  inserta
            _context.SaveChanges();  // guarda cambio

            return RedirectToAction("GetTables", "Home");
            
        }




[HttpPost]
        public async Task<IActionResult> Orders(OrderListDto orderDtos)
        {
            // Solo para depurar: verificar que venga algo
            if (orderDtos == null || orderDtos.OrderDto == null || !orderDtos.OrderDto.Any())
            {
                 TempData["Error"] = "No se recibieron productos en el pedido.";
                return RedirectToAction("Orders", "Home");
            }

            foreach (var item in orderDtos.OrderDto)
            {

                if (item.TableId == null || item.TableId == 0 )
                {
                    TempData["Error"] = "No seleccionaste una mesa.";
                    return RedirectToAction("Orders", "Home");
                }
                if (item.Waiter == null || item.Waiter == "")
                {
                    TempData["Error"] = "No seleccionaste un/a camarero/a.";
                    return RedirectToAction("Orders", "Home");
                }

                // Crear la orden
                var order = new Order()
                {
                    Name = item.Name,
                    ProductId = item.ProductId,
                    TableId = item.TableId,
                    Waiter = item.Waiter,
                    Quantity = item.Quantity,
                    State = item.State,
                    CreatAt = DateTime.Now
                };
                var tabl = _context.Table.FirstOrDefault(p => p.Id == item.TableId);
                if (tabl != null)
                {
                    tabl.Status = "Ocupada";
                    tabl.IsOccupied = false;
                    _context.Table.Update(tabl);
                }

                // Actualizar stock del producto
                var prod = _context.Products.FirstOrDefault(p => p.Id == item.ProductId);

                if (prod != null)
                {
                    prod.Stock = prod.Stock - Convert.ToInt32(item.Quantity);
                    _context.Products.Update(prod);
                }

                // Agregar la orden al contexto
                await _context.Orders.AddAsync(order);
            }

            // ? Esto es lo que faltaba: guardar todos los cambios
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Se envió la factura satisfactoriamente.";

            return RedirectToAction("Orders", "Home");
        }

       
        //bueno aqui esta la vista de la orden antes del post :v podata tengo sueño
        public async Task<IActionResult> Orders(int pageIndex, int PageIndex2, string? category, string? search, int? Id_Table)
        {

            
                  IQueryable<Product> query2 = _context.Products;
                    var orders = _context.Table
                   .Include(o => o.Orders)
                   //.Where(t => t.IsOccupied == false)
                     .ToList();

                       // var tables = _context.Table.ToList().Where(t => t.IsOccupied == false);
            var tables = _context.Table.ToList();


            var meseros = await userManager.GetUsersInRoleAsync("sala");


            ViewBag.Meseros = meseros;




            if (signInManager.IsSignedIn(User))
                        {
                        }
                        else { return RedirectToAction("Login", "Account"); }

                        // Pagination functionality
                        if (PageIndex2 < 1)
                        {
                            PageIndex2 = 1;
                        }
                        // seach funtionality




                        var product = query2.OrderByDescending(t => t.Id).Take(6);

                        decimal count2 = query2.Count(); // total del numero de paginas
                        int totalPages2 = (int)Math.Ceiling(count2 / pageSize);
                        query2 = query2.Skip((PageIndex2 - 1) * pageSize).Take(pageSize);

                        if (category != null && category.Length > 0)
                        {
                            query2 = query2.Where(p => p.Category .Contains(category)); // conteins es parecido a like
                        }
                        ViewData["PageIndex2"] = PageIndex2 ;
                        ViewData["TotalPages2"] = totalPages2; ;


                        ViewBag.Tables = tables;
                        ViewBag.Menu = query2;
                        IQueryable<Product> query = _context.Products;
                        /*
                         * 
                         *    es para el menu de abajo
                         * 
                         * 
                         * 
                        */
                        ///   IQueryable<Order> queryOrder = _context.Orders;
                        // search funtionality
                        if (search != null)
                        {
                            query = query.Where(s => s.Category.Contains(search));// agregamos una consulta de resultados
                        }
            

            // Pagination functionality
            if (pageIndex < 1)
                        {
                            pageIndex = 1;
                        }

                        decimal count = query.Count(); // total del numero de paginas
                        int totalPages = (int)Math.Ceiling(count / pageSize);
                        query = query.Skip((pageIndex - 1) * pageSize).Take(pageSize);

                        var Menutop = query.ToList();

                        ViewData["PageIndex"] = pageIndex;
                        ViewData["TotalPages"] = totalPages; ;
                        ViewBag.Menutop = Menutop;
            //          var orders = _context.Orders
            //      .Include(o => o.OrderProducts) // <-- Esto es importante
            ////  .Where(o => o.Product.Any()) // Solo órdenes con al menos un producto

            //      .ToList();


            var categ = _context.Categoria.ToList();
          
            ViewBag.categorias = categ;

            var lastNum= _context.Table.OrderByDescending(t=>t.Id).ToList().Select(t=>t.Number);



            // var MesaNum = int.Parse(Regex.Replace(lastNum, "[^0-9]", ""));

            //TempData["Success"] = "Mesa " + (MesaNum + 1) + " seleccionada.";


            ViewBag.MesaNum = lastNum;

            return View();

        }

        [AllowAnonymous]
        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}