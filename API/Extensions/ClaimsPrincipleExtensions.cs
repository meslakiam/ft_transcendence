using System.Security.Claims;
using System.Security.Authentication;
using Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace API.Extensions;


public static class ClaimsPrincipleExtensions
{
    public static async Task<AppUser> GetUserByEmail(this UserManager<AppUser> userManager, ClaimsPrincipal user)
    {
        var userToFind = await userManager.Users.FirstOrDefaultAsync(u => u.Email == user.GetUserEmail());
        return userToFind ?? throw new AuthenticationException("User not found.");
    }

    public static string GetUserEmail(this ClaimsPrincipal user)
    {
        var email = user.FindFirstValue(ClaimTypes.Email)
            ?? throw new AuthenticationException("User email claim not found.");
        return email;
    }

    public static async Task<AppUser> GetUserByEmailWithAddress(this UserManager<AppUser> userManager, ClaimsPrincipal user)
    {
        var userToFind = await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == user.GetUserEmail());
        return userToFind ?? throw new AuthenticationException("User not found.");
    }
}