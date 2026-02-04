namespace DocumentManagement.Domain;

public enum UserRole
{
	Reviewer,
	Manager,
	Finance,
	Admin,
	Viewer
}

public enum DocumentStatus
{
	Pending,
	Approved,
	Rejected
}

public enum DocumentType
{
	Invoice,
	CreditNote
}
