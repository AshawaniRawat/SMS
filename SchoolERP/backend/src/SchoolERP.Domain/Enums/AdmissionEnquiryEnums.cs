namespace SchoolERP.Domain.Enums;
public enum AdmissionEnquirySource{WalkIn=1,Website=2,Phone=3,Referral=4,SocialMedia=5,Advertisement=6,SchoolEvent=7,Agent=8,ExistingParent=9,Other=99}
public enum AdmissionEnquiryStatus{New=1,Contacted=2,FollowUp=3,Qualified=4,ApplicationStarted=5,NotInterested=6,Lost=7,Closed=8}
public enum AdmissionEnquiryClosureReason{ApplicationCreated=1,NotInterested=2,NoResponse=3,ChoseAnotherSchool=4,Duplicate=5,InvalidEnquiry=6,Other=99}
public enum AdmissionFollowUpType{PhoneCall=1,Email=2,WhatsApp=3,InPerson=4,FollowUpScheduled=5,Note=6,Other=99}
