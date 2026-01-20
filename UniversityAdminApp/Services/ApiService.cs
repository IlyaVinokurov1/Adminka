using System.Data;
using System.Text.Json;
using UniversityAdminApp.Models;

namespace UniversityAdminApp.Services
{
    public class ApiService
    {
        private readonly ApiClient _apiClient;
        private User? _currentUser;

        public User? CurrentUser => _currentUser;
        public bool IsAuthenticated => _currentUser != null;

        public ApiService(string baseUrl)
        {
            _apiClient = new ApiClient(baseUrl);
        }
        public async Task<bool> LoginAsync(string login, string password)
        {
            try
            {
                var loginDto = new { Login = login, Password = password };

                var response = await _apiClient.PostAsync<object>("/api/auth/login", loginDto);

                if (response != null)
                {
                    var jsonString = JsonSerializer.Serialize(response);
                    var jsonDoc = JsonDocument.Parse(jsonString);

                    if (jsonDoc.RootElement.TryGetProperty("user", out var userElement) ||
                        jsonDoc.RootElement.TryGetProperty("User", out userElement))
                    {
                        _currentUser = JsonSerializer.Deserialize<User>(userElement.GetRawText(), new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login error: {ex.Message}");
                return false;
            }
        }

        public void Logout()
        {
            _currentUser = null;
        }
        public async Task<List<User>?> GetUsersAsync()
        {
            return await _apiClient.GetAsync<List<User>>("/api/users");
        }

        public async Task<User?> GetUserAsync(int id)
        {
            return await _apiClient.GetAsync<User>($"/api/users/{id}");
        }

        public async Task<User?> CreateUserAsync(CreateUserDto user)
        {
            return await _apiClient.PostAsync<User>("/api/users", user);
        }

        public async Task<bool> UpdateUserAsync(int id, UpdateUserDto user)
        {
            var result = await _apiClient.PutAsync<object>($"/api/users/{id}", user);
            return result != null;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            return await _apiClient.DeleteAsync($"/api/users/{id}");
        }

        public async Task<List<User>?> GetUsersByGroupAsync(int groupId)
        {
            return await _apiClient.GetAsync<List<User>>($"/api/users/group/{groupId}");
        }
        public async Task<List<Role>?> GetRolesAsync()
        {
            try
            {
                return await _apiClient.GetAsync<List<Role>>("/api/roles");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting roles: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Group>?> GetGroupsAsync()
        {
            return await _apiClient.GetAsync<List<Group>>("/api/groups");
        }

        public async Task<Group?> GetGroupAsync(int id)
        {
            return await _apiClient.GetAsync<Group>($"/api/groups/{id}");
        }

        public async Task<Group?> CreateGroupAsync(CreateGroupDto group)
        {
            return await _apiClient.PostAsync<Group>("/api/groups", group);
        }

        public async Task<bool> UpdateGroupAsync(int id, CreateGroupDto group)
        {
            var result = await _apiClient.PutAsync<object>($"/api/groups/{id}", group);
            return result != null;
        }

        public async Task<bool> DeleteGroupAsync(int id)
        {
            return await _apiClient.DeleteAsync($"/api/groups/{id}");
        }

        public async Task<List<Subject>?> GetSubjectsAsync()
        {
            return await _apiClient.GetAsync<List<Subject>>("/api/subjects");
        }

        public async Task<Subject?> GetSubjectAsync(int id)
        {
            return await _apiClient.GetAsync<Subject>($"/api/subjects/{id}");
        }

        public async Task<Subject?> CreateSubjectAsync(CreateSubjectDto subject)
        {
            return await _apiClient.PostAsync<Subject>("/api/subjects", subject);
        }

        public async Task<bool> UpdateSubjectAsync(int id, UpdateSubjectDto subject)
        {
            var result = await _apiClient.PutAsync<object>($"/api/subjects/{id}", subject);
            return result != null;
        }

        public async Task<bool> DeleteSubjectAsync(int id)
        {
            return await _apiClient.DeleteAsync($"/api/subjects/{id}");
        }

        public async Task<List<MaterialFile>?> GetSubjectFilesAsync(int subjectId)
        {
            return await _apiClient.GetAsync<List<MaterialFile>>($"/api/files/subject/{subjectId}");
        }

        public async Task<bool> UploadFileAsync(int subjectId, string filePath, string description)
        {
            var uploadDto = new
            {
                SubjectId = subjectId,
                FilePath = filePath,
                Description = description
            };

            var result = await _apiClient.PostAsync<object>("/api/files/upload", uploadDto);
            return result != null;
        }

        public async Task<List<Chat>?> GetChatsAsync()
        {
            return await _apiClient.GetAsync<List<Chat>>("/api/chats");
        }

        public async Task<List<MessageDto>?> GetChatMessagesAsync(int chatId)
        {
            return await _apiClient.GetAsync<List<MessageDto>>($"/api/chats/{chatId}/messages");
        }

        public async Task<bool> SendMessageAsync(int chatId, string content)
        {
            var messageDto = new
            {
                Content = content,
                ChatId = chatId
            };

            var result = await _apiClient.PostAsync<object>($"/api/chats/{chatId}/messages", messageDto);
            return result != null;
        }
        public async Task<List<UserShort>?> GetTeachersAsync()
        {
            var users = await GetUsersAsync();
            return users?
                .Where(u => u.Role == "Teacher")
                .Select(u => new UserShort
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email
                })
                .ToList();
        }
        public async Task<List<UserShort>?> GetStudentsAsync()
        {
            var users = await GetUsersAsync();
            return users?
                .Where(u => u.Role == "Student")
                .Select(u => new UserShort
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email
                })
                .ToList();
        }
        public async Task<List<UserShort>?> GetUsersByRoleAsync(string roleName)
        {
            return await _apiClient.GetAsync<List<UserShort>>($"/api/users/role/{roleName}");
        }
        public async Task<User?> GetCurrentUserAsync()
        {
            return await _apiClient.GetAsync<User>("/api/users/me");
        }

    }
}