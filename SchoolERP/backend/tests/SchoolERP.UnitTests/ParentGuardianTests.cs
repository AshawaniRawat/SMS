using SchoolERP.Domain.Entities;using SchoolERP.Domain.Enums;using SchoolERP.Domain.Exceptions;using Xunit;
namespace SchoolERP.UnitTests;
public sealed class ParentGuardianTests{
 private static ParentGuardian Parent()=>ParentGuardian.Create(Guid.NewGuid(),Guid.NewGuid()," Rajesh ",null," Kumar ",null,null,"+91 9000000000",null,null,null,null,null,"Indian",null,null,null,null,null,null);
 [Fact]public void Create_normalizes_name_and_starts_active(){var x=Parent();Assert.Equal("Rajesh Kumar",x.FullName);Assert.Equal(ParentGuardianStatus.Active,x.Status);Assert.NotEqual(Guid.Empty,x.TenantId);}
 [Fact]public void Lifecycle_is_terminal(){var x=Parent();x.Inactivate();x.Activate();x.Inactivate();x.Archive();Assert.Throws<DomainException>(()=>x.Activate());}
 [Fact]public void Active_cannot_archive(){Assert.Throws<DomainException>(()=>Parent().Archive());}
 [Fact]public void Relationship_preserves_flags_and_cannot_toggle_primary_through_update(){var x=StudentGuardian.Create(Guid.NewGuid(),Guid.NewGuid(),Guid.NewGuid(),Guid.NewGuid(),GuardianRelationshipType.Father,true,true,true,true,2,"Contact first");x.Update(GuardianRelationshipType.LegalGuardian,false,false,false,3,null);Assert.True(x.IsPrimaryGuardian);Assert.Equal(3,x.DisplayOrder);}
 [Fact]public void Invalid_relationship_is_rejected(){Assert.Throws<DomainException>(()=>StudentGuardian.Create(Guid.NewGuid(),Guid.NewGuid(),Guid.NewGuid(),Guid.NewGuid(),(GuardianRelationshipType)55,false,false,false,false,0,null));}
}
