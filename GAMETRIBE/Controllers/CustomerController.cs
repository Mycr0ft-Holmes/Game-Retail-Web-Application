using GAMETRIBE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GAMETRIBE.Controllers
{
    public class CustomerController : Controller
    {

        private myContext _context;
        private IWebHostEnvironment _env;
        public CustomerController(myContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            List<Category> categories = _context.tbl_category.ToList();
            ViewData["categories"] = categories;

            List<Product> products = _context.tbl_product.ToList();
            ViewData["products"] = products;

            ViewBag.checkSession = HttpContext.Session.GetString("customerSession");
            return View();
        }

        public IActionResult customerLogin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult customerLogin(String customerEmail, String customerPassword)
        {
            var customer = _context.tbl_customer.FirstOrDefault(c => c.customer_email == customerEmail);

            if (customer != null && customer.customer_password == customerPassword)
            {
                HttpContext.Session.SetString("customerSession", customer.customer_id.ToString());
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.message = "Incorrect Username or Password";
                return View();
            }
            
        }

        public IActionResult customerRegistration()
        {
            return View();
        }

        [HttpPost]
        public IActionResult customerRegistration(Customer customer)
        {
            _context.tbl_customer.Add(customer);
            _context.SaveChanges();
            return RedirectToAction("customerLogin");
        }

        public IActionResult customerLogout()
        {
            HttpContext.Session.Remove("customerSession");
            return RedirectToAction("Index");
        }

        public IActionResult customerProfile()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("customerSession")))
            {
                return RedirectToAction("customerLogin");
            }
            else
            {
                List<Category> categories = _context.tbl_category.ToList();
                ViewData["categories"] = categories;
                var customerId = HttpContext.Session.GetString("customerSession");
                var row = _context.tbl_customer.Where(c => c.customer_id == int.Parse(customerId)).ToList();
                return View(row);
            }
            
        }

        [HttpPost]
        public IActionResult updateCustomerProfile(Customer customer)
        {
            _context.tbl_customer.Update(customer);
            _context.SaveChanges();
            return RedirectToAction("customerProfile");
        }
        public IActionResult changeProfileImage(Customer customer, IFormFile customer_image)
        {
            string ImagePath = Path.Combine(_env.WebRootPath, "customer_images", customer_image.FileName);
            FileStream fs = new FileStream(ImagePath, FileMode.Create);
            customer_image.CopyTo(fs);
            customer.customer_image = customer_image.FileName;
            _context.tbl_customer.Update(customer);
            _context.SaveChanges();

            return RedirectToAction("customerProfile");
        }

        public IActionResult ourLinks()
        {
            List<Category> categories = _context.tbl_category.ToList();
            ViewData["categories"] = categories;
            return View();
        }

        public IActionResult feedback()
        {
            List<Category> categories = _context.tbl_category.ToList();
            ViewData["categories"] = categories;
            return View();
        }

        [HttpPost]
        public IActionResult feedback(Feedback feedback)
        {
            TempData["message"] = "Thanks for your feedback.";
            _context.tbl_feedback.Add(feedback);
            _context.SaveChanges();
            return RedirectToAction("feedback");
        }

        public IActionResult productDetails(int id)
        {
            List<Category> categories = _context.tbl_category.ToList();
            ViewData["categories"] = categories;

            var products = _context.tbl_product.Where(p => p.product_id == id).ToList();

            return View(products);
        }

        public IActionResult addToCart(int prod_id, Cart cart)
        {
            string isLogin = HttpContext.Session.GetString("customerSession");
            if (isLogin != null)
            {
                cart.prod_id = prod_id;
                cart.cust_id = int.Parse(isLogin);
                cart.product_quantity = 1;
                cart.cart_status = 0;
                _context.tbl_cart.Add(cart);
                _context.SaveChanges();
                TempData["message"] = "Product Successfully Added To Cart";
                return RedirectToAction("productDetails", new { id = prod_id });  // Redirect to product details
            }
            else
            {
                return RedirectToAction("customerLogin");
            }
        }

        public IActionResult fetchCart()
        {
            List<Category> categories = _context.tbl_category.ToList();
            ViewData["categories"] = categories;

            string customerId = HttpContext.Session.GetString("customerSession");
            if (customerId != null)
            {
                var cart = _context.tbl_cart.Where(c => c.cust_id == int.Parse(customerId)).Include(c => c.product).ToList();
                return View(cart);
            }

            else
            {
                return RedirectToAction("customerLogin");
            }
            
        }

        public IActionResult removeProduct(int id)
        {
            var product = _context.tbl_cart.Find(id);
            _context.tbl_cart.Remove(product);
            _context.SaveChanges();
            return RedirectToAction("fetchCart");
        }


        public IActionResult checkout()
        {
            List<Category> categories = _context.tbl_category.ToList();
            ViewData["categories"] = categories;
            return View();
        }

    }
}
