using Library.Persistence;
using LibraryApi.Core.Dtos;
using LibraryApi.Core.Requests;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApi.Services
{
    public class MemberService
    {
        private readonly AppDbContext _appDbContext;
        private readonly ILogger <MemberService>_logger;

        public MemberService(AppDbContext appDbContext, ILogger<MemberService> logger)
        {
            
            _appDbContext = appDbContext ?? throw new ArgumentNullException(nameof(appDbContext));
            _logger = logger;

        }

        public IEnumerable<MemberDto> GetMemberList()
        {
            IList<MemberDto> list = _appDbContext.Member
                 .Select(member => new MemberDto(member.Id, member.Name, member.MemberType))
                 .ToArray();
            return new ReadOnlyCollection<MemberDto>(list);
        }
        public MemberDto CreateMember(CreaterMemberRequest request)
        {
            Member? member = _appDbContext.Member.FirstOrDefault(m => m.Name == request.Name);
            if(member is not null)
            {
                throw new ConflictException($"Member with name {request.Name} is already present!... ");
            }
            member = new Member { Name = request.Name,MemberType =  request.MemberType };
             _appDbContext.Member.Add(member);
            _appDbContext.SaveChanges();
            return new MemberDto(member.Id, member.Name, member.MemberType);
        }

    }
}
