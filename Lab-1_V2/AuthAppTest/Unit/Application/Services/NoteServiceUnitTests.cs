using AuthApp.Application.DTOs;
using AuthApp.Application.Interfaces;
using AuthApp.Application.Services;
using AuthApp.Domain.Entities;
using AuthApp.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AuthAppTest.Unit.Application.Services
{
    public class NoteServiceUnitTests
    {
        private readonly Mock<INoteRepository> _noteRepositoryMock;
        private readonly Mock<ILogger<NoteService>> _loggerMock;
        private readonly NoteService _noteService;

        private readonly Guid _testUserId = Guid.NewGuid();

        public NoteServiceUnitTests()
        {
            _noteRepositoryMock = new Mock<INoteRepository>();
            _loggerMock = new Mock<ILogger<NoteService>>();
            _noteService = new NoteService(_noteRepositoryMock.Object);
        }

        [Fact]
        public async Task GetNotesAsync_ShouldReturnFilteredNotes_WhenFiltersApplied()
        {
            var allNotes = new List<Note>
            {
                CreateTestNote("Note 1", "Content 1", new DateTime(2025, 12, 15)),
                CreateTestNote("Important Note", "Content 2", new DateTime(2025, 12, 20)),
                CreateTestNote("Note 3", "Content 3", new DateTime(2025, 11, 10))
            };

            _noteRepositoryMock
                .Setup(r => r.GetAllAsync(_testUserId))
                .ReturnsAsync(allNotes);

            var result = await _noteService.GetNotesAsync(_testUserId, "important", new DateTime(2025, 12, 1));

            Assert.Single(result);
            Assert.Equal("Important Note", result[0].Title);
            Assert.Equal(new DateTime(2025, 12, 20), result[0].CreatedAt);
        }

        [Fact]
        public async Task GetNotesAsync_ShouldReturnAllNotes_WhenNoFilters()
        {
            var allNotes = new List<Note>
            {
                CreateTestNote("Note A", "A"),
                CreateTestNote("Note B", "B")
            };

            _noteRepositoryMock
                .Setup(r => r.GetAllAsync(_testUserId))
                .ReturnsAsync(allNotes);

            var result = await _noteService.GetNotesAsync(_testUserId);

            Assert.Equal(2, result.Count);
            Assert.Equal("Note B", result[0].Title);
        }

        [Fact]
        public async Task GetNoteByIdAsync_ShouldReturnNote_WhenNoteExistsAndBelongsToUser()
        {
            var note = CreateTestNote("My Note", "Content");
            note.Id = Guid.NewGuid();

            _noteRepositoryMock
                .Setup(r => r.GetByIdAsync(note.Id))
                .ReturnsAsync(note);


            var result = await _noteService.GetNoteByIdAsync(note.Id, _testUserId);

            Assert.NotNull(result);
            Assert.Equal("My Note", result!.Title);
            Assert.Equal("Content", result.Content);
        }

        [Fact]
        public async Task GetNoteByIdAsync_ShouldReturnNull_WhenNoteDoesNotExist()
        {
            _noteRepositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Note?)null);

            var result = await _noteService.GetNoteByIdAsync(Guid.NewGuid(), _testUserId);
            Assert.Null(result);
        }


        [Fact]
        public async Task CreateNoteAsync_ShouldCreateNote_WhenTitleProvided()
        {
            var request = new CreateOrUpdateNoteRequest("New Note", "Some content");

            Note? capturedNote = null;
            _noteRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Note>()))
                .Callback<Note>(n => capturedNote = n)
                .ReturnsAsync((Note n) => n);

            var result = await _noteService.CreateNoteAsync(_testUserId, request);

            Assert.NotNull(result);
            Assert.Equal("New Note", result.Title);
            Assert.Equal("Some content", result.Content);
            Assert.Equal(_testUserId, capturedNote!.UserId);
            _noteRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Note>()), Times.Once);
        }

        [Fact]
        public async Task UpdateNoteAsync_ShouldUpdateNote_WhenNoteExistsAndBelongsToUser()
        {
            var existingNote = CreateTestNote("Old Title", "Old Content");
            existingNote.Id = Guid.NewGuid();

            var request = new CreateOrUpdateNoteRequest("Updated Title", "Updated Content");

            _noteRepositoryMock
                .Setup(r => r.GetByIdAsync(existingNote.Id))
                .ReturnsAsync(existingNote);

            var result = await _noteService.UpdateNoteAsync(existingNote.Id, _testUserId, request);

            Assert.True(result.Success);
            Assert.Null(result.ErrorMessage);
            Assert.Equal("Updated Title", existingNote.Title);
            Assert.Equal("Updated Content", existingNote.Content);
            Assert.NotNull(existingNote.UpdatedAt);
            _noteRepositoryMock.Verify(r => r.UpdateAsync(existingNote), Times.Once);
        }

        [Fact]
        public async Task UpdateNoteAsync_ShouldReturnError_WhenNoteNotFoundOrNotOwned()
        {
            _noteRepositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Note?)null);

            var request = new CreateOrUpdateNoteRequest("Title", "Content");

            var result = await _noteService.UpdateNoteAsync(Guid.NewGuid(), _testUserId, request);

            Assert.False(result.Success);
            Assert.Contains("not found", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
            _noteRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Note>()), Times.Never);
        }

        [Fact]
        public async Task DeleteNoteAsync_ShouldDeleteNote_WhenNoteExistsAndBelongsToUser()
        {
            var note = CreateTestNote("To Delete", "Content");
            note.Id = Guid.NewGuid();

            _noteRepositoryMock
                .Setup(r => r.GetByIdAsync(note.Id))
                .ReturnsAsync(note);

            var result = await _noteService.DeleteNoteAsync(note.Id, _testUserId);

            Assert.True(result.Success);
            _noteRepositoryMock.Verify(r => r.DeleteAsync(note.Id), Times.Once);
        }

        [Fact]
        public async Task DeleteNoteAsync_ShouldReturnError_WhenNoteNotFoundOrNotOwned()
        {
            _noteRepositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Note?)null);

            var result = await _noteService.DeleteNoteAsync(Guid.NewGuid(), _testUserId);

            Assert.False(result.Success);
            Assert.Contains("not found", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
            _noteRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
        }

        private Note CreateTestNote(string title, string content, DateTime? createdAt = null)
        {
            return new Note
            {
                Id = Guid.NewGuid(),
                UserId = _testUserId,
                Title = title,
                Content = content,
                CreatedAt = createdAt ?? DateTime.UtcNow
            };
        }
    }
}