function getMousePos(canvas, e){
    var rect = canvas.getBoundingClientRect(),
    scaleX = canvas.width / rect.width,
    scaleY = canvas.height / rect.height;

    return {
        x: (e.clientX - rect.left) * scaleX,
        y: (e.clientY - rect.top) * scaleY
    }
}

const canvases = document.querySelectorAll('.drawingX');

canvases.forEach(canvas => {
    const ctx = canvas.getContext('2d');

    function drawLines(e){
        var pos = getMousePos(canvas, e);
        const xPos = pos['x'];
        const yPos = pos['y'];

        ctx.clearRect(0, 0, canvas.width, canvas.height);
        ctx.beginPath();
        ctx.moveTo(0, 0);
        ctx.lineTo(xPos, yPos);
        ctx.moveTo(canvas.width, 0);
        ctx.lineTo(xPos, yPos);
        ctx.moveTo(0, canvas.height);
        ctx.lineTo(xPos, yPos);
        ctx.moveTo(canvas.width, canvas.height);
        ctx.lineTo(xPos, yPos);

        ctx.strokeStyle = '#cb0808ff';
        ctx.lineWidth = "1px";
        ctx.stroke();
    }

    function clearCanvas(){
        ctx.clearRect(0, 0, canvas.width, canvas.height);
    }

    canvas.addEventListener('mousemove', drawLines);
    canvas.addEventListener('mouseleave', clearCanvas);
});