    using System;
    using System.ComponentModel.DataAnnotations;
    using CorporateERP.Core.src.RoleFeature;

    namespace CorporateERP.Core.src.UserFeature
    {
        public class UserEntity
        {
            public const string Active = "Active";
            public const string InActive = "InActive";
            protected UserEntity() { }
            public UserEntity(string firstName, string lastName, string email, string username, RoleEntity role, string location, string phoneNumber , string gender, string passwordHash)
            {
                FirstName = firstName;
                LastName = lastName;
                Email = email;
                Username = username;
                PasswordHash=passwordHash;
                Role = role; 
                RoleId = role.Id;

                Location = location ;
                PhoneNumber = phoneNumber;
                Gender = gender;

                CreatedDate= DateOnly.FromDateTime(DateTime.UtcNow);
                CreatedTime= TimeOnly.FromDateTime(DateTime.UtcNow);
            }

            public int Id { get; protected set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public string Username { get; set; }
            public string PasswordHash { get; private set; }
            public string Location { get; set; }
            public string PhoneNumber { get; set; }
            public string Gender { get; set; }
            public string Status { get; protected set; }
            public DateOnly CreatedDate { get; protected set; }
            public TimeOnly CreatedTime { get; protected set; }
            public int RoleId { get; set; }
        public RoleEntity Role { get; set; }

        public void Activate()
        {
            Status = Active;
        }
        public void Deactivate()
        {
            Status = InActive;
        }

        public bool IsActive()
        {
            return Status == Active;
        }
        
    }
}
