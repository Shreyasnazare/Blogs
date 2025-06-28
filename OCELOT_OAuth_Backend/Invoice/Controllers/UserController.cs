using Invoice;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Users.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : Controller
    {

        static List<User> Users = new List<User> {
            new User{Id =1,Name = "TOM"  },
            new User{Id =2,Name = "john"  },
            new User{Id =3,Name = "Ron"  }
        };

        // GET: UserController
        [HttpGet("GetUsers")]
        public async Task<ActionResult<List<User>>> GetUsers()
        {
            return Ok(Users);
        }

        // GET: UserController/Details/5
        [HttpPost("GetById")]
        public ActionResult<User> GetById([FromBody] int id)
        {
            return Ok(Users.Where(x => x.Id == id).FirstOrDefault());

        }

        // GET: UserController/Create
        [HttpPost("CreateUser")]
        public ActionResult CreateUser(User oReq)
        {
            Users.Add(new User { Id = (Users.Any() ? Users.Max(x => x.Id) + 1 : 1), Name = oReq.Name  });
            return Ok();
        }

        // POST: UserController/Create
        [HttpPost("DeleteById")]
        public ActionResult DeleteById([FromBody] int id)
        {
            try
            {
                Users.RemoveAll(x => x.Id == id);
                return Ok();

            }
            catch
            {
                return View();
            }
        }

    }
}
