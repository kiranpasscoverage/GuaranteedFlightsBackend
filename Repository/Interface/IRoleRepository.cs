namespace Repository.Interface
{
    public interface IRoleRepository
    {
        /// <summary>
        /// Fetching the roleId by the rolename
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        Task<Guid> GetRoleIdByRoleName(string roleName);

    }
}
