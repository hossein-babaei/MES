using System;

namespace MES.Domain.Commands.System.SystemUser
{
    public class EditSystemUserCommand : SystemUserCommand
    {
        public EditSystemUserCommand()
        {

        }

        public EditSystemUserCommand(string id, string userName, string email, bool emailConfirmed, string phoneNumber, bool phoneNumberConfirmed, string firstName, string lastName, string avatar, string accessibleFromIpAddesses, string accessibleFromPcNames, DateTime validFrom, DateTime? validTo)
        {
            Id = id;
            UserName = userName;
            Email = email;
            EmailConfirmed = emailConfirmed;
            PhoneNumber = phoneNumber;
            PhoneNumberConfirmed = phoneNumberConfirmed;
            Firstname = firstName;
            Lastname = lastName;
            Avatar = avatar;
            AccessibleFromIpAddesses = accessibleFromIpAddesses;
            AccessibleFromPcNames = accessibleFromPcNames;
            ValidFrom = validFrom;
            ValidTo = validTo;
        }
    }
}
