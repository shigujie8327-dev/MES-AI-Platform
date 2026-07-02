import ReactECharts from 'echarts-for-react'
import { formatPercent } from '../utils/formatters'

interface Props { label: string; value: number; color: string; primary?: boolean }

export function OeeGaugeCard({ label, value, color, primary = false }: Props) {
  const percent = Math.max(0, Math.min(100, value * 100))
  const option = {
    animationDuration: 700,
    series: [{
      type: 'gauge', startAngle: 210, endAngle: -30, radius: '94%', center: ['50%', '57%'],
      pointer: { show: false }, progress: { show: true, roundCap: true, width: primary ? 14 : 9, itemStyle: { color } },
      axisLine: { roundCap: true, lineStyle: { width: primary ? 14 : 9, color: [[1, '#e8edf3']] } },
      splitLine: { show: false }, axisTick: { show: false }, axisLabel: { show: false },
      detail: { valueAnimation: true, offsetCenter: [0, '3%'], formatter: formatPercent(value), color: '#172033', fontSize: primary ? 29 : 18, fontWeight: 800 },
      title: { offsetCenter: [0, '38%'], color: '#64748b', fontSize: primary ? 12 : 10, fontWeight: 600 },
      data: [{ value: percent, name: label }],
    }],
  }
  return <ReactECharts option={option} style={{ height: primary ? 190 : 126, width: '100%' }} opts={{ renderer: 'svg' }} />
}
