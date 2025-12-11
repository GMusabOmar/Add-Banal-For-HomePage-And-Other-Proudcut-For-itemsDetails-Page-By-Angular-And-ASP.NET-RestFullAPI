using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using workSpace.DataLayer;
using workSpace.Module;

namespace workSpace.Controllers
{
    [Route("api/AngularForAPI")]
    [ApiController]
    public class AngularForAPIController : ControllerBase
    {
        [HttpGet("GetAllData")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<clsModule>> GetAllData()
        {
            var GetListData = clsDataLayer.GetAllData();
            if (GetListData != null)
                return Ok(GetListData);
            else
                return BadRequest("Not Found Data From API");
        }

        [HttpGet("GetDataByID/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<clsModule> GetDataByID(int id)
        {
            if (id <= 0)
                return BadRequest("Id must be bigger then zero");
            if (clsDataLayer.GetDataByID(id) != null)
                return Ok(clsDataLayer.GetDataByID(id));
            else return NotFound("Not found data with id = " + id);
        }

        [HttpGet("GetAllSlider")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<clsSlider>> GetAllSlider()
        {
            var GetListData = clsDataLayer.GetAllSlider();
            if (GetListData != null)
                return Ok(GetListData);
            else
                return BadRequest("Not Found Data From API");
        }
    }
}
