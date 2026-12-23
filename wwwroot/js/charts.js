"use strict";

const data = document.querySelector("#profile-data");
if (data) {
    const points = JSON.parse(data.textContent);
    drawProfile("temperature-chart", points, "Температура, °C", [
        { key: "materialTemperature", label: "Материал", color: "#b94a20", dash: [] },
        { key: "gasTemperature", label: "Газ", color: "#215e9e", dash: [6, 4] }
    ]);
    drawProfile("difference-chart", points, "Разность, К", [
        { key: "difference", label: "Материал − газ", color: "#136653", dash: [] }
    ]);
}

function drawProfile(id, points, axisLabel, series) {
    const canvas = document.getElementById(id);
    const tooltip = canvas.nextElementSibling;
    const context = canvas.getContext("2d");
    const values = points.flatMap(point => series.map(line => point[line.key]));
    const depth = points.at(-1).depth;
    const min = Math.min(...values);
    const max = Math.max(...values);
    const approximateStep = (max === min ? 2 : max - min) / 4;
    const magnitude = 10 ** Math.floor(Math.log10(approximateStep));
    const step = [1, 2, 5, 10].find(factor => factor * magnitude >= approximateStep) * magnitude;
    const lower = Math.floor((min === max ? min - 1 : min) / step) * step;
    const upper = Math.ceil((min === max ? max + 1 : max) / step) * step;
    const tickCount = Math.round((upper - lower) / step);
    const left = 64;
    let hovered = null;

    function paint() {
        const { width, height } = canvas.getBoundingClientRect();
        const ratio = window.devicePixelRatio || 1;
        canvas.width = width * ratio;
        canvas.height = height * ratio;
        context.scale(ratio, ratio);
        const top = 26;
        const bottom = height - 46;
        const right = width - 18;
        const x = value => left + (right - left) * value / depth;
        const y = value => bottom - (bottom - top) * (value - lower) / (upper - lower);

        context.font = "12px system-ui, sans-serif";
        context.fillStyle = "#526674";
        context.strokeStyle = "#dbe3e7";
        context.textAlign = "left";
        context.fillText(axisLabel, 0, 13);
        context.textAlign = "right";
        for (let index = 0; index <= tickCount; index++) {
            const value = lower + index * step;
            const position = y(value);
            strokeLine(left, position, right, position);
            context.fillText(formatNumber(Math.abs(value) < step / 1e6 ? 0 : value), left - 8, position + 4);
        }
        strokeLine(left, top, left, bottom);
        context.textAlign = "center";
        const depthTicks = width < 430 ? 3 : 6;
        for (let index = 0; index <= depthTicks; index++) {
            const value = depth * index / depthTicks;
            const position = x(value);
            strokeLine(position, bottom, position, bottom + 5);
            context.fillText(formatNumber(value), position, bottom + 19);
        }
        context.fillText("Глубина y, м", (left + right) / 2, height - 5);

        for (const line of series) {
            context.beginPath();
            context.setLineDash(line.dash);
            context.strokeStyle = line.color;
            context.lineWidth = 2.4;
            points.forEach((point, index) => {
                if (index === 0) context.moveTo(x(point.depth), y(point[line.key]));
                else context.lineTo(x(point.depth), y(point[line.key]));
            });
            context.stroke();
        }
        context.setLineDash([]);
        context.lineWidth = 1;

        if (hovered !== null) {
            const point = points[hovered];
            const position = x(point.depth);
            context.strokeStyle = "#8b9ca4";
            strokeLine(position, top, position, bottom);
            for (const line of series) {
                context.beginPath();
                context.fillStyle = line.color;
                context.arc(position, y(point[line.key]), 4, 0, 2 * Math.PI);
                context.fill();
            }
            tooltip.textContent = [
                "y = " + formatNumber(point.depth) + " м",
                ...series.map(line => line.label + ": " + formatNumber(point[line.key]))
            ].join("\n");
            tooltip.hidden = false;
            const tooltipX = position + 10 + tooltip.offsetWidth <= width
                ? position + 10
                : position - tooltip.offsetWidth - 10;
            tooltip.style.left = Math.max(0, tooltipX) + "px";
        }
    }

    function strokeLine(x1, y1, x2, y2) {
        context.beginPath();
        context.moveTo(x1, y1);
        context.lineTo(x2, y2);
        context.stroke();
    }

    canvas.addEventListener("pointermove", event => {
        const { left: offset, width } = canvas.getBoundingClientRect();
        const fraction = (event.clientX - offset - left) / (width - left - 18);
        const index = Math.max(0, Math.min(points.length - 1, Math.round(fraction * (points.length - 1))));
        if (hovered !== index) {
            hovered = index;
            paint();
        }
    });
    canvas.addEventListener("pointerleave", () => {
        hovered = null;
        tooltip.hidden = true;
        paint();
    });
    new ResizeObserver(paint).observe(canvas);
}

const standardFormat = new Intl.NumberFormat("ru-RU", { maximumFractionDigits: 3 });
const scientificFormat = new Intl.NumberFormat("ru-RU", { notation: "scientific", maximumFractionDigits: 2 });
function formatNumber(number) {
    return (number !== 0 && (Math.abs(number) < 0.001 || Math.abs(number) >= 10000)
        ? scientificFormat : standardFormat).format(number);
}
