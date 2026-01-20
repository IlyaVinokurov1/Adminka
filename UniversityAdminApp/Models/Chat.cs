using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAdminApp.Models
{
    public class Chat
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public bool IsGroupChat { get; set; }
        public int? CreatedById { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public List<ChatUserDto> Participants { get; set; } = new();
        public MessageDto? LastMessage { get; set; }
        public int UnreadCount { get; set; }
    }

    public class ChatUserDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = "";
        public bool IsAdmin { get; set; }
        public DateTime JoinedAt { get; set; }
    }

    public class MessageDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = "";
        public int ChatId { get; set; }
        public int SenderId { get; set; }
        public string SenderName { get; set; } = "";
        public DateTime SentAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public string? AttachmentUrl { get; set; }
        public string? AttachmentType { get; set; }
    }
}
