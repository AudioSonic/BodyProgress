using BodyProgress.Server.Data;
using BodyProgress.Server.Data.Enums;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BodyProgress.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfilesController : ControllerBase
    {
        private static List<UserProfile> _profiles = new List<UserProfile>
        {
            new UserProfile {Id=1, Name="Alex", MailAdress="stach.alex@yahoo.de", DateOfBirth=DateOnly.Parse("1994-12-27"), ProfilePicture="", Height=174.0M, StartBodyFat=36.0M, StartBodyWeight=110.0M, Age=32, Gender=Gender.male, BeginnDate=DateTime.Now, EndDate=DateTime.Parse("2027-12-31"), WeightGoal=82.0M, BodyFatGoal=20.0M }
        };

        // GET: api/<UserProfilesController>
        [HttpGet]
        public ActionResult<IEnumerable<UserProfile>> Get()
        {
            return Ok(_profiles);
        }

        // GET api/<UserProfilesController>/5
        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            var profile = _profiles.FirstOrDefault(p => p.Id == id);

            if(profile == null)
            {
                return NotFound();
            }

            return Ok(profile);
        }

        // POST api/<UserProfilesController>
        [HttpPost]
        public ActionResult<UserProfile> Post([FromBody] UserProfile newUserProfile)
        {
            if(_profiles.Any(p => p.Id == newUserProfile.Id))
            {
                return BadRequest("Ein Benutzerprofil mit der Id existiert bereits.");
            }

            _profiles.Add(newUserProfile);
            return CreatedAtAction(nameof(Get), new { id = newUserProfile.Id }, newUserProfile);
        }

        // PUT api/<UserProfilesController>/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] UserProfile updatedProfile)
        {
            var existingUserProfile = _profiles.FirstOrDefault(p => p.Id == id);
            if(existingUserProfile == null)
            {
                return NotFound();
            }

            existingUserProfile.Name = updatedProfile.Name;
            existingUserProfile.MailAdress = updatedProfile.MailAdress;
            existingUserProfile.DateOfBirth = updatedProfile.DateOfBirth;
            existingUserProfile.ProfilePicture = updatedProfile.ProfilePicture;
            existingUserProfile.Height = updatedProfile.Height;
            existingUserProfile.StartBodyFat = updatedProfile.StartBodyFat;
            existingUserProfile.StartBodyWeight = updatedProfile.StartBodyWeight;
            existingUserProfile.Age = updatedProfile.Age;
            existingUserProfile.Gender = updatedProfile.Gender;
            existingUserProfile.BeginnDate = updatedProfile.BeginnDate;
            existingUserProfile.EndDate = updatedProfile.EndDate;
            existingUserProfile.WeightGoal = updatedProfile.WeightGoal;
            existingUserProfile.BodyFatGoal = updatedProfile.BodyFatGoal;

            return NoContent();
        }

        // DELETE api/<UserProfilesController>/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var userProfileToDelete = _profiles.FirstOrDefault(p => p.Id == id);
            if(userProfileToDelete == null)
            {
                return NotFound("Der Benutzer wurde nicht gefunden");
            }

            _profiles.Remove(userProfileToDelete);
            return NoContent();
        }
    }
}
