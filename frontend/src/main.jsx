import React, {useEffect,useState} from 'react';
import {createRoot} from 'react-dom/client';
import {ArrowLeft,ArrowRight,CalendarDays,Check,ChevronLeft,ChevronRight,Clock,ExternalLink,MapPin,Plus,Scissors,Settings2,Users,WalletCards,X} from 'lucide-react';
import {cash,clock,dateAt,dateLabel,dayKey,days,mins,options,seed,statusText,today} from './demo';
import './style.css';

const storageKey='cadeira-demo-v1';
function load(){try{return JSON.parse(localStorage.getItem(storageKey)) || seed}catch{return seed}}
const tabItems=[['agenda','Agenda',CalendarDays],['equipe','Equipe',Users],['servicos','Serviços',Scissors],['barbearia','Barbearia',Settings2],['plano','Assinatura',WalletCards]];
const initials=name=>name.split(' ').slice(0,2).map(x=>x[0]).join('');
const id=()=>crypto.randomUUID();

function App(){
  const [data,setData]=useState(load);
  const [hash,setHash]=useState(location.hash);
  const [date,setDate]=useState(today);
  const [modal,setModal]=useState(null);
  const [note,setNote]=useState('');
  const [filter,setFilter]=useState('');
  useEffect(()=>{const change=()=>{setHash(location.hash);setModal(null)};window.addEventListener('hashchange',change);
    const sync=e=>{if(e.key===storageKey)setData(load())};window.addEventListener('storage',sync);
    return()=>{window.removeEventListener('hashchange',change);window.removeEventListener('storage',sync)}},[]);
  useEffect(()=>{if(!note)return;const timer=setTimeout(()=>setNote(''),3500);return()=>clearTimeout(timer)},[note]);
  function update(next){localStorage.setItem(storageKey,JSON.stringify(next));setData(next)}
  function notify(message){setNote(message)}
  function changed(next,message){update(next);notify(message);setModal(null)}
  function saveBooking(form,online,existing){
    const current=load();
    const slot=options(current,form.date,form.service,form.barber,existing?.id,online).find(x=>x.time===form.time);
    if(!slot)return {error:'Esse horário ficou indisponível. Escolha outro.'};
    const service=current.services.find(s=>s.id===form.service);
    const booking=existing ? {...existing,date:form.date,time:form.time,barber:slot.barber,status:'scheduled'} :
      {id:id(),date:form.date,time:form.time,barber:slot.barber,service:service.id,serviceName:service.name,minutes:service.minutes,price:service.price,
       name:form.name.trim(),contact:form.contact?.trim(),status:'scheduled',source:online?'Online':'Balcão'};
    const bookings=existing?current.bookings.map(a=>a.id===existing.id?booking:a):[...current.bookings,booking];
    update({...current,bookings});return {booking};
  }
  function status(booking, next){
    const current=load();
    update({...current,bookings:current.bookings.map(a=>a.id===booking.id?{...a,status:next}:a)});
    setModal(null);notify(statusText[next]);
  }
  const isPublic=hash.startsWith('#/b/');
  const tab=tabItems.some(x=>hash==='#/'+x[0]) ? hash.slice(2) : 'agenda';
  const selected=modal?.booking && data.bookings.find(a=>a.id===modal.booking);
  const toast=note&&<div className="toast" role="status"><Check size={17}/>{note}</div>;
  if(isPublic)return <><PublicPage data={data} saveBooking={saveBooking} status={status}/>{toast}</>;
  return <div className="workspace">
    <aside>
      <a className="brand" href="#/agenda"><span><Scissors size={23}/></span><strong>CADEIRA</strong></a>
      <div className="shop-picker"><span className="shop-mark">{initials(data.shop.name.replace('Barbearia ',''))}</span><div><b>{data.shop.name}</b><small>Painel da barbearia</small></div></div>
      <nav aria-label="Painel">{tabItems.map(([key,label,Icon])=><a key={key} href={'#/'+key} aria-current={tab===key?'page':undefined}><Icon size={19}/>{label}</a>)}</nav>
      <div className="sidebar-foot"><span className="demo-dot"/> Ambiente de demonstração</div>
    </aside>
    <main className="main">
      <header className="topbar"><span>Minha barbearia <ChevronRight size={13}/> <b>{tabItems.find(x=>x[0]===tab)[1]}</b></span><a href="#/b/linha-fina" className="button small"><ExternalLink size={15}/> Página pública</a></header>
      {tab==='agenda'&&<Agenda {...{data,date,setDate,filter,setFilter,setModal}}/>}
      {tab==='equipe'&&<><Title name="Equipe" text="Profissionais e horários de atendimento."><button className="primary" onClick={()=>setModal({kind:'barber'})}><Plus size={18}/> Adicionar profissional</button></Title>
        <div className="tiles">{data.barbers.map(b=><article className="card tile" key={b.id}><div className={'avatar '+b.color}>{initials(b.name)}</div><h2>{b.name}</h2><p>{b.hours.join(' às ')}</p><button className="button" onClick={()=>setModal({kind:'barber',barber:b})}>Editar jornada</button></article>)}</div></>}
      {tab==='servicos'&&<><Title name="Serviços" text="O catálogo que aparece na página de reservas."><button className="primary" onClick={()=>setModal({kind:'service'})}><Plus size={18}/> Novo serviço</button></Title>
        <div className="tiles">{data.services.map(s=><article className="card tile" key={s.id}><div className="avatar teal"><Scissors size={20}/></div><h2>{s.name}</h2><p>{s.minutes} min · {cash(s.price)}</p><button className="button" onClick={()=>setModal({kind:'service',service:s})}>Editar serviço</button></article>)}</div></>}
      {tab==='barbearia'&&<><Title name="Barbearia" text="Perfil público e expediente da unidade."/><form className="card settings" onSubmit={e=>{
        e.preventDefault();const f=new FormData(e.currentTarget);
        if(f.get('open')>=f.get('close'))return notify('O fechamento deve ser após a abertura.');
        const shop={name:f.get('name').trim(),address:f.get('address').trim(),open:f.get('open'),close:f.get('close'),published:f.has('published'),paused:f.has('paused')};
        if(!shop.name||!shop.address)return notify('Informe nome e endereço.');
        update({...data,shop});notify('Configurações salvas');
      }}>
      <label>Nome<input name="name" required maxLength="100" defaultValue={data.shop.name}/></label>
      <label>Endereço<input name="address" required maxLength="250" defaultValue={data.shop.address}/></label>
      <div className="split"><label>Abertura<input name="open" type="time" required defaultValue={data.shop.open}/></label><label>Fechamento<input name="close" type="time" required defaultValue={data.shop.close}/></label></div>
      <label className="toggle"><input name="published" type="checkbox" defaultChecked={data.shop.published}/> Publicar a página da barbearia</label>
      <label className="toggle"><input name="paused" type="checkbox" defaultChecked={data.shop.paused}/> Pausar novas reservas online</label>
      <button className="primary">Salvar alterações</button></form></>}
      {tab==='plano'&&<><Title name="Assinatura" text="Compare os limites e simule uma mudança de plano."/><div className="tiles">{[['Solo',39,'1 profissional'],['Equipe',89,'Até 5 profissionais']].map(([plan,price,scope])=><article key={plan} className="card tile"><h2>{plan}</h2><p className="price">{cash(price)} <small>/ mês</small></p><p>{scope} · 1 unidade</p>
        {data.plan===plan?<span className="status confirmed">Plano atual</span>:<button className="button" onClick={()=>{if(plan==='Solo'&&data.barbers.length>1)return notify('O plano Solo permite apenas 1 profissional.');update({...data,plan,ending:false});notify('Plano alterado na demonstração')}}>Simular contratação</button>}</article>)}</div><div className="card settings plan"><b>{data.ending?'Cancelamento programado no fim do período':'Renovação ativa na demonstração'}</b><button className="button" onClick={()=>setModal({kind:'plan'})}>{data.ending?'Reativar renovação':'Cancelar renovação'}</button></div></>}
    </main>
    {modal&&<Dialog title={selected?selected.name:({booking:'Novo agendamento',block:'Bloquear horário',service:'Serviço',barber:'Profissional',plan:'Assinatura'})[modal.kind]} close={()=>setModal(null)}>
      {modal.kind==='booking'&&<BookingForm data={data} initialDate={date} initialBarber={modal.barber||filter} initialTime={modal.time} save={f=>{const result=saveBooking(f,false);if(result.booking){setDate(result.booking.date);setModal(null);notify('Agendamento criado');}return result;}}/>}
      {modal.kind==='move'&&selected&&<BookingForm data={data} existing={selected} save={f=>{const result=saveBooking(f,false,selected);if(result.booking){setDate(result.booking.date);setModal(null);notify('Agendamento remarcado');}return result;}}/>}
      {modal.kind==='detail'&&selected&&<><p className="summary">{selected.serviceName} · {selected.time} · {cash(selected.price)}</p><span className={'status '+selected.status}>{statusText[selected.status]}</span><div className="actions">
        {['scheduled','confirmed'].includes(selected.status)&&<><button className="primary" onClick={()=>status(selected,'progress')}>Iniciar atendimento</button><button className="button" onClick={()=>setModal({kind:'move',booking:selected.id})}>Remarcar</button><button className="button" onClick={()=>status(selected,'missed')}>Registrar falta</button><button className="button danger" onClick={()=>status(selected,'cancelled')}>Cancelar</button></>}
        {selected.status==='progress'&&<button className="primary" onClick={()=>status(selected,'done')}>Concluir</button>}
      </div></>}
      {modal.kind==='block'&&<BlockForm data={data} date={date} save={block=>changed({...data,blocks:[...data.blocks,block]},'Horário bloqueado')}/>}
      {modal.kind==='barber'&&<Editor type="barber" item={modal.barber} save={item=>{
        if(!modal.barber&&data.barbers.length>=(data.plan==='Solo'?1:5))return 'O plano atingiu o limite de profissionais.';
        if(data.bookings.some(a=>a.barber===item.id&&a.date>=today&&!['cancelled','missed','done'].includes(a.status)&&(a.time<item.hours[0]||mins(a.time)+a.minutes>mins(item.hours[1]))))return 'Resolva os agendamentos afetados antes de editar a jornada.';
        changed({...data,barbers:modal.barber?data.barbers.map(b=>b.id===item.id?item:b):[...data.barbers,item]},'Profissional salvo');
      }}/>}
      {modal.kind==='service'&&<Editor type="service" item={modal.service} save={item=>changed({...data,services:modal.service?data.services.map(s=>s.id===item.id?item:s):[...data.services,item]},'Serviço salvo')}/>}
      {modal.kind==='plan'&&<><p>{data.ending?'A renovação volta a ficar ativa.':'O acesso continua até o fim do período simulado.'}</p><button className="primary" onClick={()=>changed({...data,ending:!data.ending},'Assinatura atualizada na demonstração')}>Confirmar</button></>}
    </Dialog>}{toast}
  </div>;
}

function Title({name,text,children}){return <section className="title"><div><h1>{name}</h1><p>{text}</p></div>{children}</section>}
function Agenda({data,date,setDate,filter,setFilter,setModal}){
  const visible=data.barbers.filter(b=>!filter||b.id===filter);
  const rows=data.bookings.filter(a=>a.date===date && (!filter||a.barber===filter));
  const active=rows.filter(a=>!['cancelled','missed'].includes(a.status));
  const start=Math.floor(Math.min(mins(data.shop.open),...active.map(a=>mins(a.time)))/60)*60;
  const end=Math.ceil(Math.max(mins(data.shop.close),...active.map(a=>mins(a.time)+a.minutes))/60)*60;
  const hourCount=Math.max(1,(end-start)/60);
  const height=hourCount*66;
  const y=min=>(min-start)*1.1;
  return <>
    <Title name="Agenda" text={dateLabel(date)}><div className="actions"><button className="button" onClick={()=>setModal({kind:'block'})}><Clock size={16}/> Bloquear horário</button><button className="primary" onClick={()=>setModal({kind:'booking'})}><Plus size={19}/> Novo agendamento</button></div></Title>
    <div className="day-report">
      <div className="day-stamp"><CalendarDays size={19}/><strong>{dateAt(date).getDate()}</strong><span>{dateAt(date).toLocaleDateString('pt-BR',{month:'short'}).replace('.','')}</span></div>
      <div><small>Agendamentos</small><strong>{active.length}</strong></div>
      <div><small>Presenças confirmadas</small><strong>{active.filter(a=>a.status==='confirmed').length}</strong></div>
      <div><small>Valor dos serviços na agenda</small><strong>{cash(active.reduce((sum,a)=>sum+a.price,0))}</strong></div>
    </div>
    <section className="card agenda">
      <div className="toolbar"><div className="actions"><button className="button icon" aria-label="Dia anterior" onClick={()=>setDate(dayKey(dateAt(date,-1)))}><ChevronLeft size={18}/></button><button className="button" onClick={()=>setDate(today)}>Hoje</button><button className="button icon" aria-label="Próximo dia" onClick={()=>setDate(dayKey(dateAt(date,1)))}><ChevronRight size={18}/></button><input aria-label="Data da agenda" type="date" value={date} onChange={e=>e.target.value&&setDate(e.target.value)}/></div><select aria-label="Filtrar profissionais" value={filter} onChange={e=>setFilter(e.target.value)}><option value="">Toda a equipe</option>{data.barbers.map(b=><option key={b.id} value={b.id}>{b.name}</option>)}</select></div>
      <div className="week">{Array.from({length:7},(_,i)=>dateAt(date,i-(dateAt(date).getDay()+6)%7)).map(d=><button key={dayKey(d)} aria-pressed={dayKey(d)===date} onClick={()=>setDate(dayKey(d))}><span>{days[d.getDay()]}</span><b>{d.getDate()}</b></button>)}</div>
      <div className="schedule-scroll"><div className="schedule" style={{gridTemplateColumns:'54px repeat('+visible.length+', minmax(154px, 1fr))'}}>
        <div className="schedule-heading"><Clock size={16}/></div>{visible.map(b=><div className="schedule-heading" key={b.id}><span className={'avatar '+b.color}>{initials(b.name)}</span><b>{b.name}</b></div>)}
        <div className="hours" style={{height}}>{Array.from({length:hourCount},(_,i)=><span key={i} style={{top:i*66+4}}>{clock(start+i*60)}</span>)}</div>
        {visible.map(b=><div className="lane" key={b.id} style={{height}}>
          {Array.from({length:hourCount},(_,i)=><button className="hour-target" key={i} aria-label={b.name+' '+clock(start+i*60)+' novo agendamento'} style={{top:i*66}} onClick={()=>setModal({kind:'booking',barber:b.id,time:clock(start+i*60)})}><Plus size={16}/></button>)}
          {data.blocks.filter(x=>x.date===date&&mins(x.end)>start&&mins(x.start)<end&&(!x.barber||x.barber===b.id)).map(x=><div className="blocked" key={x.id} style={{top:y(Math.max(start,mins(x.start))),height:(Math.min(end,mins(x.end))-Math.max(start,mins(x.start)))*1.1}}>{x.reason}</div>)}
          {active.filter(a=>a.barber===b.id).map(a=><button key={a.id} className={'event '+b.color} aria-label={a.time+', '+a.name+', '+a.serviceName+', '+statusText[a.status]} style={{top:y(mins(a.time))+2,height:Math.max(28,a.minutes*1.1-4)}} onClick={()=>setModal({kind:'detail',booking:a.id})}><b>{a.time} · {a.name}</b>{a.minutes>=45&&<span>{a.serviceName} · {statusText[a.status]}</span>}</button>)}
        </div>)}
      </div></div>
      {rows.some(a=>['cancelled','missed'].includes(a.status))&&<div className="closed">{rows.filter(a=>['cancelled','missed'].includes(a.status)).map(a=><button className="button small" key={a.id} onClick={()=>setModal({kind:'detail',booking:a.id})}>{a.time} · {a.name} · {statusText[a.status]}</button>)}</div>}
    </section>
  </>;
}

function Dialog({title,close,children}){
  const ref=React.useRef(null);
  const closeRef=React.useRef(close);
  closeRef.current=close;
  useEffect(()=>{const dialog=ref.current;dialog.showModal();return()=>dialog.close()},[]);
  return <dialog ref={ref} onCancel={e=>{e.preventDefault();closeRef.current()}} onClick={e=>{if(e.target===ref.current)close()}}><div className="dialog-body"><div className="dialog-title"><h2>{title}</h2><button className="button icon" aria-label="Fechar" onClick={close}><X size={19}/></button></div>{children}</div></dialog>;
}
function BookingForm({data,initialDate,initialBarber='',initialTime='',existing,online=false,save}){
  const [date,setDate]=useState(existing?.date||initialDate||today);
  const [service,setService]=useState(existing?.service||data.services[0]?.id||'');
  const [barber,setBarber]=useState(existing?.barber||initialBarber);
  const [time,setTime]=useState(initialTime);
  const [error,setError]=useState('');
  const slots=[...new Set(options(data,date,service,barber,existing?.id,online).map(x=>x.time))];
  const selectedService=data.services.find(s=>s.id===service);
  function submit(e){
    e.preventDefault();const f=new FormData(e.currentTarget);
    const name=existing?.name||String(f.get('name')||'').trim(), contact=existing?.contact||String(f.get('contact')||'').trim();
    if(!name||(online&&!contact))return setError('Informe seu nome e contato.');
    if(!slots.includes(time))return setError('Escolha um horário disponível.');
    const result=save({date,service,barber,time,name,contact});if(result?.error)setError(result.error);
  }
  const update=setter=>e=>{setter(e.target.value);setTime('');setError('')};
  return <form className="booking-form" onSubmit={submit}>
    <label>Serviço{existing?<span className="field-value">{existing.serviceName} · {cash(existing.price)}</span>:<select value={service} onChange={update(setService)} required>{data.services.map(s=><option key={s.id} value={s.id}>{s.name} · {s.minutes} min · {cash(s.price)}</option>)}</select>}</label>
    <div className="split"><label>Profissional<select value={barber} onChange={update(setBarber)}><option value="">Qualquer um</option>{data.barbers.map(b=><option key={b.id} value={b.id}>{b.name}</option>)}</select></label>
    <label>Data<input required type="date" min={today} max={online?dayKey(dateAt(today,29)):undefined} value={date} onChange={update(setDate)}/></label></div>
    <fieldset><legend>Horários disponíveis</legend>{slots.length?<div className="slot-periods">{[['Manhã',slots.filter(t=>mins(t)<720)],['Tarde',slots.filter(t=>mins(t)>=720&&mins(t)<1080)],['Noite',slots.filter(t=>mins(t)>=1080)]].filter(([,items])=>items.length>0).map(([label,items])=><div className="slot-period" key={label}><span>{label}</span><div className="slots">{items.map(t=><button key={t} type="button" aria-pressed={t===time} onClick={()=>{setTime(t);setError('')}}>{t}</button>)}</div></div>)}</div>:<p className="field-help">Sem horários livres. Tente outra data ou profissional.</p>}</fieldset>
    {!existing&&<div className="split"><label>Nome<input name="name" required maxLength="100" autoComplete="name"/></label><label>{online?'E-mail':'Contato (opcional)'}<input name="contact" type={online?'email':'text'} required={online} autoComplete={online?'email':'off'} maxLength="254"/></label></div>}
    {online&&<p className="field-help">Você pode cancelar ou remarcar até 2 horas antes do atendimento.</p>}
    {error&&<p role="alert" className="error">{error}</p>}
    <button className="primary" disabled={!slots.includes(time)}>{existing?'Salvar novo horário':'Confirmar agendamento'}<ArrowRight size={17}/></button>
    {!existing&&selectedService&&<p className="field-help">{selectedService.minutes} minutos · {cash(selectedService.price)} na barbearia</p>}
  </form>;
}
function PublicPage({data,saveBooking,status}){
  const [active,setActive]=useState(()=>sessionStorage.getItem('cadeira-public-booking'));
  const [move,setMove]=useState(false);
  const [cancel,setCancel]=useState(false);
  const booking=data.bookings.find(a=>a.id===active);
  const allowed=booking&&['scheduled','confirmed'].includes(booking.status);
  const beforeLimit=allowed&&new Date(booking.date+'T'+booking.time+':00').getTime()>=Date.now()+7200000;
  function booked(result){if(result.booking){setActive(result.booking.id);sessionStorage.setItem('cadeira-public-booking',result.booking.id);setMove(false)}return result}
  return <div className="public-page">
    <header className="public-top"><a className="brand" href="#/agenda"><span><Scissors size={20}/></span><strong>CADEIRA</strong></a><a className="button small" href="#/agenda"><ArrowLeft size={16}/> Painel da demo</a></header>
    <main className="public-wrap">
      <div className="shop-hero"><div className="hero-inner"><span className="hero-mark"><Scissors size={38}/></span><h1>{data.shop.name}</h1><p><MapPin size={17}/>{data.shop.address}</p><p><Clock size={17}/>{data.shop.open} às {data.shop.close}</p></div><div className="stripes" aria-hidden="true"/></div>
      <section className="card public-card">
        {booking&&!move?<><h2>Seu agendamento</h2><div className="receipt"><span className={'status '+booking.status}>{statusText[booking.status]}</span><h3>{booking.serviceName}</h3><p>{dateLabel(booking.date)} · {booking.time}</p><p>{data.barbers.find(b=>b.id===booking.barber)?.name} · {cash(booking.price)}</p></div>
          <div className="actions">{booking.status==='scheduled'&&new Date(booking.date+'T'+booking.time+':00').getTime()>Date.now()&&<button className="primary" onClick={()=>status(booking,'confirmed')}>Confirmar presença</button>}
          {beforeLimit&&data.shop.published&&!data.shop.paused&&<button className="button" onClick={()=>setMove(true)}>Remarcar</button>}{beforeLimit&&<button className="button danger" onClick={()=>setCancel(true)}>Cancelar</button>}
          <button className="button" onClick={()=>{setActive(null);sessionStorage.removeItem('cadeira-public-booking')}}>Marcar outro horário</button></div>
          {allowed&&!beforeLimit&&<p className="field-help">Para alterar este horário, fale com a barbearia.</p>}</>
        :data.shop.published&&!data.shop.paused?<><h2>{move?'Escolha um novo horário':'Reserve seu horário'}</h2><BookingForm data={data} online existing={move?booking:undefined} initialDate={dayKey(dateAt(today,1))} save={form=>booked(saveBooking(form,true,move?booking:undefined))}/>{move&&<button className="button" onClick={()=>setMove(false)}>Voltar à reserva</button>}</>
        :<><h2>Reservas online pausadas</h2><p>Entre em contato com a barbearia para combinar um horário.</p></>}
      </section>
      <footer>Ambiente de demonstração. Use dados fictícios.</footer>
    </main>
    {cancel&&<Dialog title="Cancelar agendamento?" close={()=>setCancel(false)}><p>A vaga volta a ficar disponível na agenda.</p><div className="actions"><button className="button" onClick={()=>setCancel(false)}>Manter reserva</button><button className="primary" onClick={()=>{status(booking,'cancelled');setCancel(false)}}>Cancelar agendamento</button></div></Dialog>}
  </div>;
}
function BlockForm({data,date,save}){
  const [error,setError]=useState('');
  return <form className="booking-form" onSubmit={e=>{
    e.preventDefault();const f=new FormData(e.currentTarget);
    const block={id:id(),date:f.get('date'),barber:f.get('barber'),start:f.get('start'),end:f.get('end'),reason:f.get('reason').trim()};
    if(block.end<=block.start||!block.reason)return setError('Confira o motivo e o intervalo.');
    if(data.bookings.some(a=>a.date===block.date&&(!block.barber||a.barber===block.barber)&&!['cancelled','missed'].includes(a.status)&&a.time<block.end&&mins(a.time)+a.minutes>mins(block.start)))return setError('Há um atendimento nesse período. Resolva a reserva primeiro.');
    save(block);
  }}>
    <label>Profissional<select name="barber"><option value="">Toda a equipe</option>{data.barbers.map(b=><option value={b.id} key={b.id}>{b.name}</option>)}</select></label>
    <label>Data<input name="date" type="date" required defaultValue={date} min={today}/></label>
    <div className="split"><label>Início<input name="start" type="time" required/></label><label>Fim<input name="end" type="time" required/></label></div>
    <label>Motivo<input name="reason" required maxLength="80" placeholder="Ex. intervalo ou folga"/></label>{error&&<p className="error" role="alert">{error}</p>}<button className="primary">Bloquear horário</button>
  </form>;
}
function Editor({type,item,save}){
  const [error,setError]=useState('');
  return <form className="booking-form" onSubmit={e=>{
    e.preventDefault();const f=new FormData(e.currentTarget),name=f.get('name').trim();
    if(!name)return setError('Informe o nome.');
    if(type==='barber'){
      if(f.get('start')>=f.get('end'))return setError('O fim da jornada deve ser após o início.');
      setError(save({id:item?.id||id(),name,color:item?.color||'teal',hours:[f.get('start'),f.get('end')]})||'');
    }else setError(save({id:item?.id||id(),name,price:Number(f.get('price')),minutes:Number(f.get('minutes'))})||'');
  }}><label>Nome<input name="name" defaultValue={item?.name} required maxLength="100"/></label>
    {type==='barber'?<div className="split"><label>Início da jornada<input type="time" name="start" required defaultValue={item?.hours[0]||'09:00'}/></label><label>Fim da jornada<input type="time" name="end" required defaultValue={item?.hours[1]||'18:00'}/></label></div>:
    <div className="split"><label>Duração em minutos<input name="minutes" type="number" min="5" max="360" required defaultValue={item?.minutes||30}/></label><label>Preço em reais<input name="price" type="number" min="0" max="10000" step=".01" required defaultValue={item?.price??55}/></label></div>}
    {error&&<p className="error" role="alert">{error}</p>}<button className="primary">Salvar</button>
  </form>;
}
createRoot(document.getElementById('root')).render(<App/>);
