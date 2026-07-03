import ReactECharts from 'echarts-for-react'
import { ChartColumnBig } from 'lucide-react'
import type { HourlyProduction } from '../types/dashboard'
import { useI18n } from '../i18n'

export function HourlyProductionChart({ data }: { data: HourlyProduction[] }) {
  const { t } = useI18n()
  const option = {
    animationDuration: 650,
    tooltip: { trigger: 'axis', backgroundColor: '#172033', borderWidth: 0, textStyle: { color: '#fff', fontSize: 11 } },
    legend: { right: 4, top: 0, textStyle: { color: '#64748b', fontSize: 10 }, itemWidth: 10, itemHeight: 10 },
    grid: { left: 42, right: 16, top: 38, bottom: 28 },
    xAxis: { type: 'category', data: data.map((item) => item.hourLabel), axisLine: { lineStyle: { color: '#cbd5e1' } }, axisTick: { show: false }, axisLabel: { color: '#64748b', fontSize: 10 } },
    yAxis: { type: 'value', splitLine: { lineStyle: { color: '#edf1f5' } }, axisLabel: { color: '#94a3b8', fontSize: 10 }, axisLine: { show: false } },
    series: [
      { name: t('target'), type: 'line', data: data.map((item) => item.targetQty), symbol: 'none', lineStyle: { color: '#94a3b8', width: 1.5, type: 'dashed' } },
      { name: t('actual'), type: 'bar', data: data.map((item) => item.actualQty), barMaxWidth: 28, itemStyle: { color: '#2878d7', borderRadius: [6, 6, 0, 0], shadowBlur: 6, shadowColor: 'rgba(37,99,235,.16)' }, emphasis: { itemStyle: { color: '#1559ab' } } },
    ],
  }
  return (
    <section className="dashboard-card h-full rounded-xl p-4">
      <header className="flex items-center justify-between"><div className="flex items-center gap-2"><ChartColumnBig size={17} className="text-blue-700" /><h2 className="text-sm font-extrabold uppercase tracking-wider text-slate-800">{t('hourlyProduction')}</h2></div><span className="text-[10px] font-semibold text-slate-400">{t('pcsPerHour')}</span></header>
      <ReactECharts className="hourly-production-chart" option={option} opts={{ renderer: 'svg' }} />
    </section>
  )
}
