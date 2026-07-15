// Student Admission

// new Chart(document.getElementById("studentChart"), {

//     type: 'bar',

//     data: {

//         labels: ["Jan", "Feb", "Mar", "Apr", "May", "Jun"],

//         datasets: [{

//             label: "Students",

//             data: [35, 48, 62, 44, 80, 91],

//             backgroundColor: [
//                 "#2563eb",
//                 "#3b82f6",
//                 "#60a5fa",
//                 "#93c5fd",
//                 "#1d4ed8",
//                 "#2563eb"
//             ]

//         }]

//     },

//     options: {

//         responsive: true,

//         plugins: {

//             legend: {

//                 display: false

//             }

//         }

//     }

// });


// Attendance

// new Chart(document.getElementById("attendanceChart"), {

//     type: 'doughnut',

//     data: {

//         labels: ["Present", "Absent"],

//         datasets: [{

//             data: [94, 6],

//             backgroundColor: [

//                 "#10b981",

//                 "#ef4444"

//             ]

//         }]

//     }

// });



// Fee Collection

// new Chart(document.getElementById("feeChart"), {

//     type: 'line',

//     data: {

//         labels: ["Jan", "Feb", "Mar", "Apr", "May", "Jun"],

//         datasets: [{

//             label: "Fees",

//             data: [20000, 25000, 18000, 35000, 41000, 52000],

//             fill: true,

//             borderColor: "#2563eb",

//             backgroundColor: "rgba(37,99,235,.2)",

//             tension: .4

//         }]

//     }

// });




// Result

// new Chart(document.getElementById("resultChart"), {

//     type: 'pie',

//     data: {

//         labels: ["A", "B", "C", "Fail"],

//         datasets: [{

//             data: [45, 30, 18, 7],

//             backgroundColor: [

//                 "#10b981",

//                 "#2563eb",

//                 "#f59e0b",

//                 "#ef4444"

//             ]

//         }]

//     }

// });

// Sidebar Collapse

// const menu = document.getElementById("menu-toggle");

// menu.addEventListener("click", () => {

//     document.getElementById("sidebar")
//         .classList.toggle("collapsed");

// });


// ================= Student Chart =================
const studentChart = document.getElementById("studentChart");

if (studentChart) {
    new Chart(document.getElementById("studentChart"), {

        type: "bar",

        data: {

            labels: ["Jan", "Feb", "Mar", "Apr", "May", "Jun"],

            datasets: [{

                label: "Admissions",

                data: [30, 42, 55, 38, 70, 85],

                backgroundColor: "#2563eb",

                borderRadius: 10

            }]

        },


        options: {

            responsive: true,

            plugins: {

                legend: {

                    display: false

                }

            }

        }

    });
}



// ================= Attendance =================
const attendanceChart = document.getElementById("attendanceChart");

if (attendanceChart) {

    new Chart(document.getElementById("attendanceChart"), {

        type: "doughnut",

        data: {

            labels: ["Present", "Absent"],

            datasets: [{

                data: [92, 8],

                backgroundColor: [

                    "#10b981",

                    "#ef4444"

                ]

            }]

        }

    });
}


// ================= Fee Chart =================

const feeChart = document.getElementById("feeChart");

if (feeChart) {
    new Chart(document.getElementById("feeChart"), {

        type: "line",

        data: {

            labels: ["Jan", "Feb", "Mar", "Apr", "May", "Jun"],

            datasets: [{

                label: "Fees",

                data: [20000, 28000, 25000, 40000, 45000, 52000],

                borderColor: "#2563eb",

                backgroundColor: "rgba(37,99,235,.15)",

                fill: true,

                tension: .4

            }]

        }

    });

}

// ================= Result Chart =================

const resultChart = document.getElementById("resultChart");

if (resultChart) {
    new Chart(document.getElementById("resultChart"), {

        type: "pie",

        data: {

            labels: ["A Grade", "B Grade", "C Grade", "Fail"],

            datasets: [{

                data: [40, 30, 20, 10],

                backgroundColor: [

                    "#10b981",

                    "#2563eb",

                    "#f59e0b",

                    "#ef4444"

                ]

            }]

        }

    });
}
// Dark Mode

const theme = document.getElementById("theme-toggle");

theme.addEventListener("click", () => {

    document.body.classList.toggle("dark-mode");

});


document.querySelectorAll(".counter").forEach(counter => {

    counter.innerText = "0";

    const update = () => {

        const target = +counter.getAttribute("data-target");

        const count = +counter.innerText;

        const increment = target / 60;

        if (count < target) {

            counter.innerText = Math.ceil(count + increment);

            setTimeout(update, 20);

        }
        else {

            counter.innerText = target;

        }

    };

    update();

});

window.onload = function () {

    document.getElementById("loader").style.display = "none";

}