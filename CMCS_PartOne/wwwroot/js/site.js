function directToSignUpOptions() {
    window.location.href = "/Home/SignUpOptions";
}

function directToWelcomePage() {
    window.location.href = "/Home/Index";
}

function directToLoginPage() {
    window.location.href = "/Identity/Account/Login";
}

function directToLecturerSignUp() {
    window.location.href = "/IndependentLecturer/Register";
}

function directToCoordinatorSignUp() {
    window.location.href = "/ProgrammeCoordinator/Register";
}

function directToManagerSignUp() {
    window.location.href = "/AcademicManager/Register";
}

function LecturerHomePage() {
    window.location.href = "/IndependentLecturer/Index";
}

function CoordinatorHomePage() {
    window.location.href = "/ProgrammeCoordinator/Index";
}
function ManagerHomePage() {
    window.location.href = "/AcademicManager/Index";
}

function directToClaimStatusPage() {
    window.location.href = "/Claim/ViewClaimStatus";
}

function directToSubmitClaimPage() {
    window.location.href = "/Claim/SubmitClaim";
}

function directToReviewClaimsPage() {
    window.location.href = "/Claim/ReviewClaim";
}

function directToAllClaimStatus() {
    window.location.href = "/Claim/ViewAllClaimStatus";
}

function directToAllClaimStatusManager() {
    window.location.href = "/Claim/ViewAllClaimStatusManager";
}

function directToApproveClaimPage() {
    window.location.href = "/Claim/ApproveClaim";
}

function directToCreateRolePage() {
    window.location.href = "/Roles/Create";
}

function directToAssignRolesPage() {
    window.location.href = "/Roles/AssignRole";
}

function showTooltip() {
    var tooltip = document.getElementById("tooltip");
   
    if (tooltip.classList.contains("tooltip-visible")) {
        tooltip.classList.remove("tooltip-visible");
    } else {
        tooltip.classList.add("tooltip-visible");
    }
}