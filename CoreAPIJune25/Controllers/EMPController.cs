using Microsoft.AspNetCore.Mvc;
using CoreAPIJune25.Model;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CoreAPIJune25.Controllers
{
    //[Route("api/[controller]")]
    [Route("EMP")]
    [ApiController]
    public class EMPController : ControllerBase
    {
        EmployeeDB dbobj=new EmployeeDB();
        // GET: api/<EMPController>
        [HttpGet]
        [Route("GetAlltab")]
        public List<Employee> Get()
        {
            return dbobj.SelectDB();
        }

        // GET api/<EMPController>/5
        [HttpGet]
        [Route("gettabWithId/{id}")]
        public Employee Get(int id)
        {
            var getEmployee = dbobj.SelectDB().Where(x => x.Id == id).FirstOrDefault();
                return getEmployee;
        }

        // POST api/<EMPController>
        [HttpPost]
        [Route("posttab")]
        public void Post([FromBody] EmployeeDTO objcls)
        {
            dbobj.InsertDB(objcls);
        }

        // PUT api/<EMPController>/5
        [HttpPut]
        [Route("Updatetab/{id}")]
        public void Put(int id, [FromBody] Employee clsobj)
        {
            dbobj.UpdateDB(clsobj);
        }

        // DELETE api/<EMPController>/5
        [HttpDelete]
        [Route("deletetab/{id}")]
        public void Delete(int id)
        {
            dbobj.DeleteDB(id);
        }
    }
}
