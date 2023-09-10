
using Moq;
using System;
using Solaris.DAL;
using Solaris.BLL.Account;
using System.Collections.Generic;
using Solaris.Modal.Models;

namespace Solaris.UnitTests.Solaris.BLL.Moq
{
    internal class UserDetailsBLLMock : IUserDetailsBLL
    {
        public Mock<IUserDetailsBLL> MockedUserDetailsBLL { get; } = new Mock<IUserDetailsBLL>();

        public UserDetailsBLLMock()
        {

            MockedUserDetailsBLL.Setup(x => x.AuthenticateUser(It.IsAny<LoginModal>()))
                                .Returns(new AuthenticateUser_Result());

            MockedUserDetailsBLL.Setup(x => x.Add(It.IsAny<UserDetailsModel>(), It.IsAny<Guid>()))
                                .Returns(1);

            MockedUserDetailsBLL.Setup(x => x.Delete(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<Guid>()))
                                .Returns(1);

            MockedUserDetailsBLL.Setup(x => x.Get(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<string>()))
                                .Returns(new List<UserDetailsGet_Result>());

            MockedUserDetailsBLL.Setup(x => x.NewGet(It.IsAny<Guid>(), It.IsAny<Guid?>(), It.IsAny<string>()))
                                .Returns(new List<UserDetailsGet_Result>());

            MockedUserDetailsBLL.Setup(x => x.GetModuleDetails())
                                .Returns(new List<ModuleDetailsGet_Result>());

            MockedUserDetailsBLL.Setup(x => x.Update(It.IsAny<UserDetailsModel>(), It.IsAny<Guid>()))
                                .Returns(1);

            MockedUserDetailsBLL.Setup(x => x.UsersPermissionGet(It.IsAny<Guid?>(), It.IsAny<int?>(), It.IsAny<Guid?>()))
                                .Returns(new List<UserDetailsWithPermissionGet_Result>());
        }

        public int? Add(UserDetailsModel model, Guid UserID)
        {
            throw new NotImplementedException();
        }

        public AuthenticateUser_Result AuthenticateUser(LoginModal model)
        {
            throw new NotImplementedException();
        }

        public int Delete(Guid ID, int LocalAuthorityCareID, Guid UserID)
        {
            throw new NotImplementedException();
        }

        public List<UserDetailsGet_Result> Get(Guid UserID, Guid? ID, string UserName = null)
        {
            throw new NotImplementedException();
        }

        public List<ModuleDetailsGet_Result> GetModuleDetails()
        {
            throw new NotImplementedException();
        }

        public List<UserDetailsGet_Result> NewGet(Guid UserID, Guid? ID, string UserName = null)    
        {
            throw new NotImplementedException();
        }

        public int? Update(UserDetailsModel model, Guid UserID)
        {
            throw new NotImplementedException();
        }

        public List<UserDetailsWithPermissionGet_Result> UsersPermissionGet(Guid? ID, int? ModuleID, Guid? LocalAuthorityCareID = null)
        {
            throw new NotImplementedException();
        }
    }



}
