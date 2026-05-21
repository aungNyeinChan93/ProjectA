using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectA.api.Filters;

namespace ProjectA.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ServiceFilter(typeof(ResponseTimeFilter))]
    public class TestController : ControllerBase
    {
        [Authorize]
        [HttpGet("test-one")]
        public async Task<IActionResult> TestOne()
        {
            return Ok("test one");
        }


        [Permission("P.View")]
        [HttpGet("test-two")]
        public async Task<IActionResult> TestTwo()
        {
            return Ok("test two");
        }

        [Permission("P.Create")]
        [HttpGet("test-three")]
        public async Task<IActionResult> TestThree()
        {
            return Ok("test three");
        }


        [Authorize(Policy = "test:admin")]
        [HttpGet("test-four")]
        public async Task<IActionResult> TestFour()
        {
            return Ok("test four");
        }

        [HttpGet("test-five")]
        public async Task<IActionResult> TestFive()
        {
            throw new Exception("test exception");
            //return Ok("test five");
        }
    }
}
