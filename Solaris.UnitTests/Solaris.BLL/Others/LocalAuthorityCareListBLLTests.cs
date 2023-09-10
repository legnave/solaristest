using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;
using Solaris.Modal.Models;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class LocalAuthorityCareListBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfLocalAuthorityCareListGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                    var newId = Guid.NewGuid();
                    var id = 1;
                    var isActive = false;
                    var localAuthorityCareId = 1;

                    var result = localAuthorityCareListBLL.Get(id, localAuthorityCareId,isActive, newId);

                    Assert.IsType<List<LocalAuthorityCareListGet_Result>>(result);
                }
            }

        }

        [Fact]
        public async Task LocalAuthorityCareListReportCountGet_WhenCalled_ShouldReturnListOflocalAuthorityCareListReportCountGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                    var localAuthorityCareId = Guid.NewGuid();

                    var result = localAuthorityCareListBLL.LocalAuthorityCareListReportCountGet(localAuthorityCareId);

                    Assert.IsType<List<localAuthorityCareListReportCountGet_Result>>(result);
                }
            }
        }

        [Fact]
        public async Task LocalAuthorityCareDocumentDetailsGet_WhenCalled_ShouldReturnListOfLocalAuthorityCareDocumentDetailsGetWithCount_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                    var localAuthorityCareId = 1;

                    var result = localAuthorityCareListBLL.LocalAuthorityCareDocumentDetailsGet(localAuthorityCareId);

                    Assert.IsType<List<LocalAuthorityCareDocumentDetailsGetWithCount_Result>>(result);
                }
            }
        }

        [Fact]
        public async Task View_WhenCalled_ShouldReturnLocalAuthorityCareListViewModel()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                    var localAuthorityCareId = Guid.NewGuid();

                    var result = localAuthorityCareListBLL.View(localAuthorityCareId);

                    Assert.IsType<LocalAuthorityCareListViewModel>(result);
                }
            }
        }

        [Fact]
        public async Task ViewDetails_WhenCalled_ShouldReturnLocalAuthorityCareListViewModel()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                    var localAuthorityCareId = Guid.NewGuid();

                    var result = localAuthorityCareListBLL.ViewDetails(localAuthorityCareId);

                    Assert.IsType<LocalAuthorityCareListViewModel>(result);
                }
            }
        }


        [Fact]
        public async Task LocalAuthorityCareImagesGet_WhenCalled_ShouldReturnListOfLocalAuthorityCareImagesGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                    var id = 1;
                    var localAuthorityCareId = 1;
                    int month = 8, year = 2023;

                    var result = localAuthorityCareListBLL.LocalAuthorityCareImagesGet(id, localAuthorityCareId, month, year);

                    Assert.IsType<List<LocalAuthorityCareImagesGet_Result>>(result);
                }
            }
        }


        [Fact]
        public async Task ActiveChildDetails_WhenCalled_ShouldReturnListOfActiveChildDetailsGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                    var result = localAuthorityCareListBLL.ActiveChildDetails();

                    Assert.IsType<List<ActiveChildDetailsGet_Result>>(result);
                }
            }
        }

        [Fact]
        public async Task ExternalDocumentGet_WhenCalled_ShouldReturnListOfLocalAuthorityCareDocumentDetailsGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                    var id = 1;
                    var localAuthorityCareId = 1;
                    int typeId = 8;

                    var result = localAuthorityCareListBLL.ExternalDocumentGet(id, localAuthorityCareId, typeId);

                    Assert.IsType<List<LocalAuthorityCareDocumentDetailsGet_Result>>(result);
                }
            }
        }


        [Fact]
        public async Task Insert_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                var data = new LocalAuthorityCareListViewModel();
                var userId = Guid.NewGuid();

                var result = localAuthorityCareListBLL.Insert(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task LocalAuthorityCareDocumentInsert_WhenCalled_ShouldThrowAnException()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                var data = new LocalAuthorityCareDocumentDetailsGet_Result();
                var userId = Guid.NewGuid();
                int moduleId = 1;

                Assert.Throws<NotImplementedException>(() => localAuthorityCareListBLL.LocalAuthorityCareDocumentInsert(data, userId, moduleId));

            }
        }

        [Fact]
        public async Task LocalAuthorityCareImagesInsert_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                var data = new LocalAuthorityCareImagesGet_Result();

                var result = localAuthorityCareListBLL.LocalAuthorityCareImagesInsert(data);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Update_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                var data = new LocalAuthorityCareListViewModel();
                var userId = Guid.NewGuid();

                var result = localAuthorityCareListBLL.Update(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                var id = 1;
                var userId = Guid.NewGuid();

                var result = localAuthorityCareListBLL.Delete(id, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task DeleteGallaryImage_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                var id = 1;

                var result = localAuthorityCareListBLL.DeleteGallaryImage(id);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task ExternalDocumentDelete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                var id = 1;
                var moduleId = 1;
                var userId = Guid.NewGuid();

                var result = localAuthorityCareListBLL.ExternalDocumentDelete(id, moduleId, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task UpdatePrimaryOutcomes_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                var updatedValue = 1;
                var updatedType = "test";
                var id = Guid.NewGuid();

                var result = localAuthorityCareListBLL.UpdatePrimaryOutcomes(id, updatedType, updatedValue);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task EndPlacement_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var localAuthorityCareListBLL = fixture.LocalAuthorityCareListBLL;

                var isPlacement = false;
                var id = Guid.NewGuid();
                var userId = Guid.NewGuid();

                var result = localAuthorityCareListBLL.EndPlacement(id, userId, isPlacement);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
