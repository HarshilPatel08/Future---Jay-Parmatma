using Auth.Application.DTOs;
using Auth.Domain;
using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using Auth.Domain.ValueObjects;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Auth.Application.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<RegisterResponseDto>>
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Role> _roleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterCommandHandler(
        IRepository<User> userRepository,
        IRepository<Role> roleRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<RegisterResponseDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Check if user already exists
        var existingUsers = await _userRepository.FindAsync(
            u => u.Email.Value == request.Email.ToLowerInvariant(), 
            cancellationToken);
        
        if (existingUsers.Any())
        {
            return Result.Failure<RegisterResponseDto>("Email is already registered.");
        }

        // Hash password
        var passwordHash = new PasswordHash(_passwordHasher.HashPassword(request.Password));

        // Create user
        var email = new Email(request.Email);
        var user = new User(email, passwordHash);

        // Assign default USER role
        var userRole = await _roleRepository.FindAsync(r => r.Name == Roles.User, cancellationToken);
        var role = userRole.FirstOrDefault();
        
        if (role != null)
        {
            user.AddRole(role);
        }

        // Save user
        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new RegisterResponseDto
        {
            UserId = user.Id,
            Email = user.Email.Value,
            Message = "Registration successful"
        });
    }
}


