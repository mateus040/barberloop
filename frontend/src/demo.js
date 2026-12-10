export const dayKey = d => new Date(d.getTime()-d.getTimezoneOffset()*60000).toISOString().slice(0,10);
export const dateAt = (key, offset = 0) => { const date = new Date(key+'T12:00:00'); date.setDate(date.getDate()+offset); return date; };
export const today = dayKey(new Date());
export const days = ['Dom','Seg','Ter','Qua','Qui','Sex','Sáb'];
export const cash = value => new Intl.NumberFormat('pt-BR',{style:'currency',currency:'BRL'}).format(value);
export const clock = min => String(Math.floor(min/60)).padStart(2,'0') + ':' + String(min%60).padStart(2,'0');
export const mins = time => Number(time.slice(0,2))*60 + Number(time.slice(3));
export const dateLabel = date => new Intl.DateTimeFormat('pt-BR',{day:'numeric',month:'long',weekday:'long'}).format(dateAt(date));
export const statusText = {scheduled:'Agendado',confirmed:'Confirmado',progress:'Em atendimento',done:'Concluído',cancelled:'Cancelado',missed:'Falta'};
const barbers = [
  {id:'leo',name:'Leo Martins',color:'teal',hours:['09:00','18:00']},
  {id:'rafa',name:'Rafa Costa',color:'gold',hours:['09:00','18:00']},
  {id:'dani',name:'Dani Alves',color:'lilac',hours:['10:00','18:00']}
];
const services = [
  {id:'cut', name:'Corte clássico', minutes:30, price:55},
  {id:'combo', name:'Corte + barba', minutes:60, price:90},
  {id:'beard', name:'Barba na navalha', minutes:30, price:40}
];
const bookings = [
  ['leo','09:00','combo','Bruno Oliveira','confirmed'],['rafa','09:30','cut','Caio Mendes','scheduled'],
  ['dani','10:00','combo','Pedro Ribeiro','confirmed'],['leo','10:30','beard','Felipe Lima','scheduled'],
  ['rafa','11:00','combo','Lucas Ferreira','confirmed'],['dani','11:30','cut','André Santos','scheduled'],
  ['leo','13:00','combo','João Silva','scheduled'],['rafa','13:30','combo','Gustavo Melo','scheduled']
].map(([barber,time,service,name,status],i) => ({id:'demo-'+i,barber,time,service,name,status,date:today,source:'Balcão', ...snapshot(service)}));
function snapshot(id){const s=services.find(x=>x.id===id);return {serviceName:s.name,minutes:s.minutes,price:s.price}}
export const seed = {shop:{name:'Barbearia Linha Fina',address:'Rua Harmonia, 420 · Vila Madalena, São Paulo',open:'09:00',close:'18:00',published:true,paused:false}, barbers, services, bookings, blocks:[{id:'almoço',barber:'rafa',date:today,start:'12:00',end:'13:00',reason:'Intervalo'}],plan:'Equipe',ending:false};
export function options(data,date,serviceId,barberId,exclude,online=true){
  const service=data.services.find(s=>s.id===serviceId);
  if(!service || (online && (!data.shop.published || data.shop.paused))) return [];
  const now=new Date();
  const todayKey=dayKey(now);
  const max=dayKey(dateAt(todayKey,29));
  if(date<todayKey || (online && date>max)) return [];
  const existing=data.bookings.find(a=>a.id===exclude);
  const duration=existing?.minutes ?? service.minutes;
  const slots=[];
  const overlap=(a,b,c,d)=>a<d && c<b;
  for(const barber of data.barbers.filter(b=>!barberId||b.id===barberId)){
    const from=Math.max(mins(data.shop.open),mins(barber.hours[0]));
    const to=Math.min(mins(data.shop.close),mins(barber.hours[1]));
    for(let start=Math.ceil(from/15)*15; start+duration<=to; start+=15){
      const time=clock(start), end=start+duration;
      const instant=new Date(date+'T'+time+':00').getTime();
      if(online && instant<now.getTime()+7200000) continue;
      if(data.blocks.some(b=>b.date===date && (!b.barber||b.barber===barber.id)&&overlap(start,end,mins(b.start),mins(b.end)))) continue;
      if(data.bookings.some(a=>a.date===date && a.id!==exclude && a.barber===barber.id && !['cancelled','missed'].includes(a.status) && overlap(start,end,mins(a.time),mins(a.time)+a.minutes))) continue;
      slots.push({barber:barber.id,time});
    }
  }
  return slots.sort((a,b)=>a.time.localeCompare(b.time)||a.barber.localeCompare(b.barber));
}
