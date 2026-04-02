using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IStudyMaterialRepository;

public interface IStudyMaterialRepository
{
   Task<StudyMaterial?> GetStudyMaterialAsync(int classId, int organizationId, int studyMaterialId);
   Task<List<StudyMaterial>> GetAllStudyMaterialAsync(int classId, int organizationId);
   Task<bool> RemoveStudyMaterialAsync(int classId, int organizationId, int studyMaterialId);


   Task SaveChangesInStudyMaterialTable();
}