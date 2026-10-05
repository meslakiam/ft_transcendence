// Exercise 02.05 TS — A Type for Every Value: Parcel tracker record, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const serialNumber = 9007199254740993n; // the scanner's serial (BigInt)
const parcelId = Symbol('parcel'); // a unique id

// TODO Task 1 — the Parcel type and the parcel
// Hover types: serialNumber →            parcelId →
// deliveredAt vs giftMessage: what is the difference in the type?

// TODO Task 2

// TODO Task 3 — the 2 errors:
// typeof … === 'null' →
// `Parcel id: ${parcelId}` →
// Which error would each one give in plain JavaScript, and when?

// TODO Task 4 — the 3 errors:
// let status …            →
// parcelStatus = 'in transit' (number variable) →
// parcelStatus = 'in-transit' →

// TODO Task 5
