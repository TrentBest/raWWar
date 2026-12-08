using TheSingularityWorkshop.raWWar.Formations;

// This example demonstrates raWWar's organizational formation lifecycle.
// The observations below are deterministic host-supplied fixtures. They do not
// move a soldier, run pathfinding, or prove Gesture/Physics integration.

var formation = FormationCoordinator.Create("drill-field-alpha", rankCount: 1, filesPerRank: 1);

var fallIn = formation.TryIssueFallIn([
    new FormationQueueMember("soldier-001", QueueOrder: 0)
]);
Require(fallIn.Accepted, "Fall In order should be accepted.");
formation = fallIn.After;
Show("Order issued; slot is reserved, not occupied.", formation);

var approaching = formation.Members.Single();
var incompleteObservation = formation.TryObserveApproach(new FormationMemberObservation(
    approaching.MemberId, approaching.OrderRevision,
    SlotPositionConfirmed: true, FacingConfirmed: false,
    Blocked: false, PhysicallyClear: false));
Require(incompleteObservation.Accepted && !incompleteObservation.After.IsFormed,
    "Position without facing confirmation must not settle the member.");
formation = incompleteObservation.After;
Show("Position confirmed; facing is not yet confirmed.", formation);

approaching = formation.Members.Single();
var arrival = formation.TryObserveApproach(new FormationMemberObservation(
    approaching.MemberId, approaching.OrderRevision,
    SlotPositionConfirmed: true, FacingConfirmed: true,
    Blocked: false, PhysicallyClear: false));
Require(arrival.Accepted && arrival.After.IsFormed,
    "Matching position and facing confirmation should settle the one-member formation.");
formation = arrival.After;
Show("Host confirms position and facing.", formation);

var fallOut = formation.TryIssueFallOut("soldier-001", "egress-west");
Require(fallOut.Accepted, "Fall Out order should be accepted.");
formation = fallOut.After;
var releasing = formation.Members.Single();
Show("Fall Out ordered; slot remains reserved for release.", formation);

var notYetClear = formation.TryObserveClearance(new FormationMemberObservation(
    releasing.MemberId, releasing.OrderRevision,
    SlotPositionConfirmed: false, FacingConfirmed: false,
    Blocked: false, PhysicallyClear: false));
Require(notYetClear.Accepted &&
        notYetClear.After.Members.Single().SlotState == FormationSlotState.ReservedForRelease,
    "A release order without physical-clearance evidence must retain the reservation.");
formation = notYetClear.After;
Show("No clearance evidence; slot is still reserved.", formation);

var clearance = formation.TryObserveClearance(new FormationMemberObservation(
    releasing.MemberId, releasing.OrderRevision,
    SlotPositionConfirmed: false, FacingConfirmed: false,
    Blocked: false, PhysicallyClear: true));
Require(clearance.Accepted &&
        clearance.After.Members.Single().SlotState == FormationSlotState.Available,
    "Only explicit clearance evidence may release the slot.");
formation = clearance.After;
Show("Host confirms physical clearance.", formation);

Console.WriteLine();
Console.WriteLine("PASS: command, reservation, observation, occupancy, release, and clearance remain distinct.");
Console.WriteLine("LIMIT: this example does not move actors or validate the provenance of host observations.");
return 0;

static void Show(string heading, FormationCoordinator formation)
{
    var member = formation.Members.Single();
    var readiness = formation.Readiness;
    Console.WriteLine(heading);
    Console.WriteLine($"  formation revision: {formation.Revision}");
    Console.WriteLine($"  member state:       {member.MemberState}");
    Console.WriteLine($"  slot state:         {member.SlotState}");
    Console.WriteLine($"  formed:             {readiness.IsFormed}");
    Console.WriteLine($"  available slots:    {readiness.AvailableSlots}/{readiness.Capacity}");
    Console.WriteLine();
}

static void Require(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}
