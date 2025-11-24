
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalk.CustomActionFilters;
using NZWalk.Data;
using NZWalk.Models.Domain;
using NZWalk.Models.DTO;
using NZWalk.Repositories;

namespace NZWalk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;

        public RegionsController(NZWalksDbContext dbContext,IRegionRepository regionRepository, IMapper mapper)
        {
            this.dbContext = dbContext;
            this.regionRepository = regionRepository;
            this.mapper = mapper;
        }

        //GET All Regions
        [HttpGet]
        //[Authorize(Roles ="Reader")]
        public async Task<IActionResult> GetAll()
        {
            //AppDomain Model
            var regionsDomain = await regionRepository.GetAllAsync();

            //Map Domain Model to DTO
            //var regionsDto = new List<RegionDto>();
            //foreach (var regionDomain in regionsDomain)
            //{
            //    regionsDto.Add(new RegionDto()
            //    {
            //        Id = regionDomain.Id,
            //        Code = regionDomain.Code,
            //        Name = regionDomain.Name,
            //        RegionImageUrl = regionDomain.RegionImageUrl
            //    });

            //}

            //Map Domain Model to DTO
           var regionsDto= mapper.Map<List<RegionDto>>(regionsDomain) ;
            return Ok(regionsDto);


//Without database displaying some data
            //var regions = new List<Region>
            //{
            //    new Region
            //    {
            //        Id=Guid.NewGuid(),
            //        Name="Auckland Region",
            //        Code="AKL",
            //        RegionImageUrl="https://www.istockphoto.com/detail/2232158375"
            //    },new Region
            //    {
            //        Id=Guid.NewGuid(),
            //        Name="Los Angelous Region",
            //        Code="LAS",
            //        RegionImageUrl="https://www.istockphoto.com/detail/2232158374"
            //    }
            //};
            //return Ok(regions);
        }


        //GET Single Region
        [HttpGet]
        [Route("{id:Guid}")]
        //[Authorize(Roles ="Reader")]

        public async Task<IActionResult> GetById( [FromRoute] Guid id)
        {
            //var region=dbContext.Regions.Find(id);
            //ora
            var regionDomain = await regionRepository.GetByIdAsync(id);

            if (regionDomain == null)
            {
                return NotFound();
            }

            //Map/Convert Region Domain Model to DTO
            //var regionsDto = new RegionDto() 
            //{ 
            //    Id = regionDomain.Id,
            //    Code = regionDomain.Code,
            //    Name = regionDomain.Name,
            //    RegionImageUrl = regionDomain.RegionImageUrl };


            //Map/Convert Region Domain Model to DTO
            var regionsDto = mapper.Map<RegionDto>(regionDomain);

            //Retrun DTO back to client
            return Ok(regionsDto);
        }

        //Post Create New Region
        [HttpPost]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> CreatAsync([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
          



                //Map or convert DTO to Domain Model
                var regionDomainModel = mapper.Map<Region>(addRegionRequestDto);


                //var regionDomainModel = new Region
                //{
                //    Code = addRegionRequestDto.Code,
                //    Name = addRegionRequestDto.Name,
                //    RegionImageUrl = addRegionRequestDto.RegionImageUrl

                //};


                //Use a Domain Model to create Region
                await dbContext.Regions.AddAsync(regionDomainModel);
                await dbContext.SaveChangesAsync();
                //Map Domain Model back to DTO

                var regionDto = mapper.Map<RegionDto>(regionDomainModel);
                //var regionDto = new RegionDto
                //{
                //    Id = regionDomainModel.Id,
                //    Code = regionDomainModel.Code,
                //    Name = regionDomainModel.Name,
                //    RegionImageUrl = regionDomainModel.RegionImageUrl
                //};

                return Ok(regionDto);
        
        }

        //Update the current region
        //https://localhost:port/api/regions/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        //[Authorize(Roles ="Writer")]

        public async Task<IActionResult> UpdateAsync([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
        {
            //Map DTO to Domain Model
            var regionDomainModel = mapper.Map<Region>(updateRegionRequestDto);
            //var regionDomainModel = new Region
            //{
            //    Code = updateRegionRequestDto.Code,
            //    Name = updateRegionRequestDto.Name,
            //    RegionImageUrl = updateRegionRequestDto.RegionImageUrl
            //};

            regionDomainModel= await regionRepository.UpdateAsync(id, regionDomainModel);
            
            if (regionDomainModel == null)
            {
                return NotFound();
            }


            //Convet Domain Model to DTO
            var regionDTO = mapper.Map<RegionDto>(regionDomainModel);

            //var regionDTO = new RegionDto
            //{
            //    Id = regionDomainModel.Id,
            //    Code = regionDomainModel.Code,
            //    Name = regionDomainModel.Name,
            //    RegionImageUrl = regionDomainModel.RegionImageUrl
            //};

            return Ok(regionDTO);



        }
        //Delete Region
        [HttpDelete]
        [Route("{id:guid}")]
        //[Authorize(Roles ="Writer")]

        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var regionDomainModel = await regionRepository.DeleteAsync(id);
            //Save the changes
            await dbContext.SaveChangesAsync();

            if (regionDomainModel == null)
            {
                return NotFound();
            }



            //return deleted Region back
            //Map Domain model to DTO
            var regionDto = mapper.Map<RegionDto>(regionDomainModel);

            //var regionDto = new RegionDto
            //{
            //    Id = regionDomainModel.Id,
            //    Code = regionDomainModel.Code,
            //    Name = regionDomainModel.Name,
            //    RegionImageUrl = regionDomainModel.RegionImageUrl
            //};

            return Ok(regionDto);
            }

    }
}
