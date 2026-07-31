using apitest.data;
using apitest.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.SqlServer.Server;
using System.Data;
using System.Text.Json.Nodes;

namespace apitest.Controllers
{
    [Route("api/[controller]")]
    public class OrderController : Controller
    {
        private readonly identity identity;
        private readonly IConfiguration configuration;

        public OrderController(identity identity, IConfiguration configuration)
        {
            this.identity = identity;
            this.configuration = configuration;
        }
        // 5th A question
        [HttpPost("AddCustomer")]
        public IActionResult AddCustomer([FromBody] dynamic payload)
        {
            if (payload == null) return BadRequest(new { msg = "data not FOund sen data on payload"});

            Customer customer = new Customer
            {
                Name = payload.name,
                MobileNumber = payload.mobileNumber,
                Address = payload.address,
            };
            identity.Customers.Add(customer);
            identity.SaveChanges();

            return Ok(new { 
                status = 200,
                customer
            });
        }

        // 5th B question
        [HttpPost("AddProduct")]
        public IActionResult AddProduct([FromBody] dynamic payload)
        {
            if (payload == null) return BadRequest(new { msg = "data not FOund sen data on payload" });

            Product product = new Product
            {
                Name = payload.name,
                Price = payload.price,
                Tax = payload.tax,
                CategoryId = payload.categoryId,
                IsActive = true
            };
            identity.Products.Add(product);
            identity.SaveChanges();

            return Ok(new
            {
                status = 200,
                product
            });

        }
        // 2nd Question
        [HttpPost("SaveOrder")]
        public IActionResult SaveOrder([FromBody] dynamic payload)
        {
            try
            {

            if (payload == null) return BadRequest(new { msg = "data not FOund sen data on payload" });
            
            // order insert
            // bill Amount Calculation
            int billAmount = 0;
            int totalTax = 0;
            foreach(var item in payload.items)
            {
                int price = item.price;
                int quantity = item.quantity;
                billAmount = billAmount + (price * quantity);

                // tax calulation 
                int productId = item.productId;
                var product = identity.Products.FirstOrDefault(p => p.Id == productId);
                if(product == null) return BadRequest(new { msg = "Product Not Found with this specific id" });
                totalTax = totalTax + (product.Tax * quantity);
            }

            // Tax addition Inclusively
            billAmount = billAmount + totalTax;


            Order order = new Order
            {
                CustomerId = payload.customerId,
                OrderTypeId = payload.orderTypeId,
                OrderStatusId = 1,
                BillAmount = billAmount,
                PaidAmount = billAmount,
                TotalTaxAmount = totalTax,
                DiscountAmount = payload.discountAmount,
                ModifiedDateTime = DateTime.UtcNow,
                DeliveryDate = payload.deliveryDate
            };
            identity.Orders.Add(order);
            identity.SaveChanges();

            // orderitems insert
            foreach (var item in payload.items) {

                // tax caluculation
                int productId = item.productId;
                var product = identity.Products.FirstOrDefault(p => p.Id == productId);
                if (product == null) return BadRequest(new { msg = "Product Not Found with this specific id" });
                int productTax = product.Tax;
                int quantity = item.quantity;

                int tax = 0;
                tax = tax + (productTax * quantity);

                OrderItem orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    Quantity = item.quantity,
                    Price = item.price,
                    FreeQuantity = item.freeQuantity,
                    ProductId = item.productId,
                    CategoryId = item.categoryId,
                    ItemStatus = "packing",
                    TotalPrice = (item.price * item.quantity) + tax,
                    ModifiedDateTime = DateTime.UtcNow
                };
                identity.OrderItems.Add(orderItem);
                identity.SaveChanges();
            }
            // transaction insert

            foreach (var item in payload.payments)
            {
                Transaction Transaction = new Transaction
                {
                    OrderId = order.Id,
                    Amount = item.amount,
                    PaymentTypeId = item.paymentTypeId,
                    TransDate = DateOnly.FromDateTime(DateTime.UtcNow),
                    TransDateTime = DateTime.UtcNow,
                    IsRefunded = false
                };
                identity.Transaction.Add(Transaction);
                identity.SaveChanges();
            }

            return Ok(new
            {
                status = 200,
                msg = "Order placed Succeessfully ",
                order
            });

            }catch(Exception e)
            {
                return StatusCode(500, new
                {
                    msg = e.Message,
                    errror = e.InnerException,
                    trace = e.StackTrace
                });
            }
        }

        // 3nd Question
        [HttpGet("getOrders")]
        public IActionResult getOrders(DateOnly FromDate , DateOnly ToDate)
        {
            SqlConnection con = new SqlConnection(configuration.GetConnectionString("dbserver"));
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("dbo.GetOrders", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FromDate", FromDate);
                cmd.Parameters.AddWithValue("@ToDate", ToDate);

                SqlDataAdapter sql = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sql.Fill(ds);
                var value = ds.Tables[0];

                return Ok(new
                {
                    status = 200,
                    value
                });

            }catch(Exception e)
            {
                return StatusCode(500, new
                {
                    msg = e.Message,
                    error = e.InnerException,
                    trace = e.StackTrace
                });

            }
            finally
            {
                con.Close();
            }
        }


        // GET: OrderController
        public ActionResult Index()
        {
            return View();
        }

        // GET: OrderController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: OrderController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: OrderController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: OrderController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: OrderController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: OrderController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: OrderController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
