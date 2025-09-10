window.renderGradeChart = (labels, data) => {
    if (!window.Chart) return;
    var ctx = document.getElementById('gradeChart').getContext('2d');
    if (window._gradeChart) window._gradeChart.destroy();
    window._gradeChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Notlar',
                data: data,
                backgroundColor: 'rgba(13,202,240,0.5)',
                borderColor: 'rgba(13,202,240,1)',
                borderWidth: 1
            }]
        },
        options: {
            scales: { y: { beginAtZero: true, max: 100 } }
        }
    });
};
window.getTheme = () => document.body.getAttribute('data-theme') || '';
window.setTheme = (theme) => document.body.setAttribute('data-theme', theme);
window.downloadCsv = (csv, filename) => {
    var blob = new Blob([csv], { type: 'text/csv' });
    var url = URL.createObjectURL(blob);
    var a = document.createElement('a');
    a.href = url;
    a.download = filename;
    document.body.appendChild(a);
    a.click();
    setTimeout(() => { document.body.removeChild(a); URL.revokeObjectURL(url); }, 100);
};
