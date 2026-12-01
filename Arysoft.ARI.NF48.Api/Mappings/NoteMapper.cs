using Arysoft.ARI.NF48.Api.Models;
using Arysoft.ARI.NF48.Api.Models.DTOs;

namespace Arysoft.ARI.NF48.Api.Mappings
{
    public static class NoteMapper
    {
        public static NoteItemDto ToDetailDto(this Note item)
        {
            return new NoteItemDto
            {
                ID = item.ID,
                OwnerID = item.OwnerID,
                Text = item.Text,
                Status = item.Status,
                Created = item.Created,
                Updated = item.Updated,
                UpdatedUser = item.UpdatedUser
            };
        } // ToItemDto

        public static Note ToNote(this NoteCreateDto itemDto)
        {
            return new Note
            {
                OwnerID = itemDto.OwnerID,
                Text = itemDto.Text,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToNote

        public static Note ToNote(this NoteUpdateDto itemDto)
        {
            return new Note
            {
                ID = itemDto.ID,
                Text = itemDto.Text,
                Status = itemDto.Status,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToNote

        public static Note ToNote(this NoteDeleteDto itemDto)
        {
            return new Note
            {
                ID = itemDto.ID,
                UpdatedUser = itemDto.UpdatedUser
            };
        } // ToNote

    } // NoteMapper
}