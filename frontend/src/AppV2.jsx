import React, { useEffect, useMemo, useState } from "react";
import { createRoot } from "react-dom/client";
import {
  ArrowLeft,
  ArrowRight,
  CalendarDays,
  Check,
  ChevronLeft,
  ChevronRight,
  Clock,
  MapPin,
  Menu,
  Moon,
  Sun,
  Plus,
  Scissors,
  Search,
  Settings,
  Users,
  WalletCards,
  X,
  MessageCircle,
  ExternalLink,
} from "lucide-react";
import {
  cash,
  clock,
  dateAt,
  dateLabel,
  dayKey,
  mins,
  options,
  seed,
  statusText,
} from "./demo";
import "./v2.css";
import "./refined.css";
import "./polish.css";
import "./selection.css";
import "./experience.css";
import "./button-interactions.css";
import "./fields.css";
import Select from "./Select";
import RealApp from "./RealApp";
import { dataMode } from "./api";

const ThemeContext = React.createContext(null);
const KEY = "hora-de-corte-demo-v2";
const today = () => dayKey(new Date());
const uid = () => crypto.randomUUID();
const initial = () => ({
  ...seed,
  shop: {
    ...seed.shop,
    name: "Sete & Meio",
    address: "Rua Harmonia, 420 · Vila Madalena, São Paulo",
  },
  reminder: { enabled: true, minutes: 60 },
  bookings: seed.bookings.map((b) => ({
    ...b,
    presence: b.status === "confirmed" ? "confirmed" : "pending",
    status: b.status === "confirmed" ? "scheduled" : b.status,
  })),
});
function read() {
  try {
    const data = JSON.parse(localStorage.getItem(KEY));
    return data?.shop && data?.bookings ? data : initial();
  } catch {
    return initial();
  }
}
function useStore() {
  const [data, set] = useState(read);
  useEffect(() => {
    const sync = (e) => {
      if (e.key === KEY) set(read());
    };
    window.addEventListener("storage", sync);
    return () => window.removeEventListener("storage", sync);
  }, []);
  function save(fn) {
    const next = typeof fn === "function" ? fn(read()) : fn;
    localStorage.setItem(KEY, JSON.stringify(next));
    set(next);
    return next;
  }
  return [data, save];
}
const stateName = {
  ...statusText,
  scheduled: "Agendado",
  progress: "Em atendimento",
  done: "Concluído",
  cancelled: "Cancelado",
  missed: "Falta",
};
const identity = (n) =>
  n
    .split(" ")
    .slice(0, 2)
    .map((x) => x[0])
    .join("")
    .toUpperCase();
const offset = (d, n) => dayKey(dateAt(d, n));
const dateShort = (d) =>
  new Intl.DateTimeFormat("pt-BR", { day: "2-digit", month: "short" }).format(
    dateAt(d),
  );
const dateTime = (d, t) => new Date(d + "T" + t + ":00");
function Logo() {
  return <a className="logo" href="#/" aria-label="Corteno — página inicial"><span className="corteno-symbol" aria-hidden="true"><img src="/images/corteno-referencia.png" alt="" /></span><span className="corteno-wordmark">Corteno</span></a>;
}
function searchParams() {
  return new URLSearchParams(window.location.hash.split("?")[1] || "");
}
function normalizeSearch(value) {
  return value.normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLocaleLowerCase("pt-BR").trim();
}
function SearchForm({ data, initial = {}, onSearch, compact = false }) {
  const [service, setService] = useState(initial.service || "");
  const [location, setLocation] = useState(initial.location || "");
  const [date, setDate] = useState(initial.date || "");
  function submit(event) {
    event.preventDefault();
    onSearch({ service, location: location.trim(), date });
  }
  return <form className={"search-panel" + (compact ? " search-panel-compact" : "")} onSubmit={submit}>
    <div className="search-panel-heading"><div><h2>Encontre seu próximo horário</h2><p>Escolha o serviço e a região para começar.</p></div></div>
    <div className="search-fields">
      <label><span>Serviço</span><Select aria-label="Serviço" value={service} onChange={event => setService(event.target.value)}><option value="">Todos os serviços</option>{data.services.map(item => <option key={item.id} value={item.id}>{item.name}</option>)}</Select></label>
      <label><span>Cidade ou bairro</span><div className="search-input-wrap"><MapPin size={17}/><input aria-label="Cidade ou bairro" value={location} onChange={event => setLocation(event.target.value)} placeholder="Ex.: Vila Madalena" /></div></label>
      <label><span>Data desejada</span><input aria-label="Data desejada" type="date" min={today()} max={offset(today(),29)} value={date} onChange={event => setDate(event.target.value)}/></label>
      <Button variant="primary" type="submit"><Search size={17}/> Buscar barbearias</Button>
    </div>
    <p className="search-footnote">Busca demonstrativa com dados fictícios.</p>
  </form>;
}
function toSearch(filters) {
  const params = new URLSearchParams();
  Object.entries(filters).forEach(([key,value]) => { if(value) params.set(key,value); });
  window.location.hash = "#/encontrar" + (params.size ? "?" + params.toString() : "");
}
const serviceDescriptions = {
  cut: "Corte de cabelo com acabamento.",
  combo: "Corte de cabelo e cuidado com a barba no mesmo atendimento.",
  beard: "Modelagem e acabamento da barba com navalha.",
};
function serviceDescription(service) {
  return service.description ?? serviceDescriptions[service.id] ?? "";
}
function Status({ booking }) {
  const label =
    booking.status === "scheduled" && booking.presence === "confirmed"
      ? "Presença confirmada"
      : stateName[booking.status];
  return (
    <span
      className={
        "badge " +
        (booking.status === "scheduled" && booking.presence === "confirmed"
          ? "confirmed"
          : booking.status)
      }
    >
      {label}
    </span>
  );
}
function Button({
  children,
  onClick,
  variant = "",
  type = "button",
  disabled = false,
}) {
  return (
    <button
      type={type}
      disabled={disabled}
      onClick={onClick}
      className={"button " + variant}
    >
      {children}
    </button>
  );
}
function Modal({ title, close, children }) {
  const ref = React.useRef(null);
  useEffect(() => {
    ref.current?.showModal();
    return () => ref.current?.close();
  }, []);
  return (
    <dialog
      ref={ref}
      onCancel={(e) => {
        e.preventDefault();
        close();
      }}
      onClick={(e) => {
        if (e.target === ref.current) close();
      }}
    >
      <div className="dialog-header">
        <h2>{title}</h2>
        <button className="icon-button" aria-label="Fechar" onClick={close}>
          <X />
        </button>
      </div>
      {children}
    </dialog>
  );
}
function DemoApp() {
  const [theme, setTheme] = useState(() => localStorage.getItem("barberloop-theme") || "light");
  useEffect(() => { document.documentElement.dataset.theme = theme; localStorage.setItem("barberloop-theme", theme); }, [theme]);
  const [data, save] = useStore();
  const [route, setRoute] = useState(location.hash || "#/");
  const [notice, setNotice] = useState("");
  const [dialog, setDialog] = useState(null);
  useEffect(() => {
    const f = () => {
      setRoute(location.hash || "#/");
      setDialog(null);
      window.scrollTo(0, 0);
    };
    window.addEventListener("hashchange", f);
    return () => window.removeEventListener("hashchange", f);
  }, []);
  useEffect(() => {
    if (notice) {
      const t = setTimeout(() => setNotice(""), 3500);
      return () => clearTimeout(t);
    }
  }, [notice]);
  const announce = (msg) => setNotice(msg);
  function setBooking(id, patch) {
    save((d) => ({
      ...d,
      bookings: d.bookings.map((a) => (a.id === id ? { ...a, ...patch } : a)),
    }));
  }
  function book(form, existing, online = true) {
    if (dateTime(form.date, form.time).getTime() <= Date.now())
      return { error: "Escolha um horário futuro." };
    const d = read();
    const found = options(
      d,
      form.date,
      form.service,
      form.barber,
      existing?.id,
      online,
    ).find(
      (x) =>
        x.time === form.time && (!form.assigned || x.barber === form.assigned),
    );
    if (!found)
      return {
        error: "Esse horário acabou de ser reservado. Escolha outro horário.",
      };
    const service = d.services.find((s) => s.id === form.service);
    if (!service) return { error: "Serviço indisponível." };
    const item = existing
      ? {
          ...existing,
          date: form.date,
          time: form.time,
          barber: found.barber,
          presence: "pending",
          status: "scheduled",
        }
      : {
          id: uid(),
          date: form.date,
          time: form.time,
          barber: found.barber,
          service: service.id,
          serviceName: service.name,
          minutes: service.minutes,
          price: service.price,
          name: form.name,
          contact: form.contact,
          status: "scheduled",
          presence: "pending",
          source: online ? "Online" : "Balcão",
        };
    save({
      ...d,
      bookings: existing
        ? d.bookings.map((a) => (a.id === existing.id ? item : a))
        : [...d.bookings, item],
    });
    return { item };
  }
  let page;
  if (route.startsWith("#/painel"))
    page = (
      <Dashboard
        {...{ data, save, book, setBooking, announce, dialog, setDialog }}
      />
    );
  else if (route.startsWith("#/barbearia"))
    page = <Shop {...{ data, book, setBooking, announce }} />;
  else if (route.startsWith("#/encontrar")) page = <Discover data={data} />;
  else if (route.startsWith("#/para-barbearias")) page = <OwnerLanding />;
  else if (route.startsWith("#/cadastro")) page = <Access register />;
  else if (route.startsWith("#/entrar")) page = <Access />;
  else page = <Landing data={data} />;
  return (
    <ThemeContext.Provider value={{ theme, setTheme }}>
      {page}
      {notice && (
        <div className="toast" role="status">
          <Check size={18} />
          {notice}
        </div>
      )}
    </ThemeContext.Provider>
  );
}
function ThemeToggle() {
  const { theme, setTheme } = React.useContext(ThemeContext);
  const dark = theme === "dark";
  return <button className="theme-toggle" type="button" onClick={() => setTheme(dark ? "light" : "dark")} aria-label={dark ? "Ativar modo claro" : "Ativar modo escuro"} title={dark ? "Ativar modo claro" : "Ativar modo escuro"}>{dark ? <Sun size={18}/> : <Moon size={18}/>}</button>;
}
function PublicHeader() {
  const [open, setOpen] = useState(false);
  return <header className="public-nav" onKeyDown={event => { if (event.key === "Escape" && open) { setOpen(false); event.currentTarget.querySelector(".nav-menu-toggle")?.focus(); } }}><Logo/><div className="nav-actions"><nav id="public-links" className={open ? "nav-open" : ""} aria-label="Navegação principal">
    <a href="#/encontrar">Encontrar barbearia</a><a href="#/para-barbearias">Para barbearias</a><a className="nav-login" href="#/entrar">Entrar</a><a className="button nav-cta" href="#/cadastro">Começar agora <ArrowRight size={16}/></a>
  </nav><ThemeToggle/><button className="nav-menu-toggle" type="button" onClick={() => setOpen(!open)} aria-label={open ? "Fechar menu" : "Abrir menu"} aria-expanded={open} aria-controls="public-links">{open ? <X size={21}/> : <Menu size={21}/>}</button></div></header>;
}
function Access({ register = false }) {
  return <div className="public"><PublicHeader/><main className="content access-layout">
    <div className="access-intro"><a className="back" href="#/para-barbearias"><ArrowLeft size={16}/> Para barbearias</a><p className="eyebrow">CORTENO PARA BARBEARIAS</p><h1>Mais tempo para<br/><em>o seu negócio.</em></h1><p>Uma experiência pensada para organizar sua agenda e aproximar você dos seus clientes.</p><div className="access-points"><span><Check size={17}/> Agenda em um só lugar</span><span><Check size={17}/> Equipe e serviços organizados</span><span><Check size={17}/> Reservas online para seus clientes</span></div></div>
    <div className="access-card"><p className="eyebrow">{register ? "COMECE POR AQUI" : "ÁREA DA BARBEARIA"}</p><h2>{register ? "Cadastre sua barbearia" : "Bem-vindo de volta"}</h2><p>{register ? "Preencha seus dados para conhecer a experiência." : "Acesse a demonstração do painel da sua barbearia."}</p><p className="info">Demonstração: nenhum cadastro ou autenticação real é realizado.</p>
      <form className="form" onSubmit={e => {e.preventDefault(); location.hash = "#/painel";}}>
        {register && <><label>Seu nome<input required maxLength="100" autoComplete="name"/></label><label>Nome da barbearia<input required maxLength="100" autoComplete="organization"/></label></>}
        <label>E-mail<input type="email" required autoComplete="email"/></label><label>Senha<input type="password" required minLength="8" autoComplete={register ? "new-password" : "current-password"}/></label>
        <Button variant="primary" type="submit">{register ? "Criar conta de demonstração" : "Entrar na demonstração"} <ArrowRight size={16}/></Button>
      </form><p className="access-switch">{register ? "Já tem uma conta? " : "Ainda não tem conta? "}<a href={register ? "#/entrar" : "#/cadastro"}>{register ? "Entrar" : "Cadastre sua barbearia"}</a></p><a className="access-demo-link" href="#/painel">Explorar painel sem cadastro <ArrowRight size={15}/></a>
    </div></main><Footer/></div>;
}
function OwnerLanding() {
  return <div className="public owner-page"><PublicHeader/><main>
    <section className="owner-hero"><div className="owner-hero-copy"><p className="eyebrow light">FEITO PARA QUEM CUIDA DE CADA DETALHE</p><h1>Seu talento merece<br/><em>uma agenda à altura.</em></h1><p>Organize os atendimentos da sua barbearia, apresente sua equipe e deixe seus clientes escolherem o melhor horário.</p><div className="row wrap"><a className="button primary" href="#/cadastro">Começar demonstração <ArrowRight size={17}/></a><button className="button hero-secondary" onClick={() => document.getElementById("planos")?.scrollIntoView({behavior:"smooth"})}>Conhecer os planos</button></div><small>Explore a plataforma com dados fictícios.</small></div></section>
    <section className="owner-section"><div className="owner-heading"><p className="eyebrow">MAIS CLAREZA NO SEU DIA</p><h2>O cuidado começa<br/>antes da cadeira.</h2><p>Da primeira reserva à organização da equipe, tudo no lugar para você focar no atendimento.</p></div><div className="owner-features"><article><CalendarDays/><h3>Agenda organizada</h3><p>Visualize os atendimentos e acompanhe a disponibilidade da equipe.</p></article><article><Scissors/><h3>Seu espaço online</h3><p>Apresente serviços, profissionais e horários aos clientes.</p></article><article><Users/><h3>Equipe por perto</h3><p>Organize profissionais, jornadas e informações em um só painel.</p></article></div></section>
    <section className="owner-preview"><div><p className="eyebrow light">UMA ROTINA MAIS SIMPLES</p><h2>Menos tempo organizando.<br/><em>Mais tempo fazendo.</em></h2><p>Conheça a demonstração do painel e veja como a sua barbearia pode acompanhar o dia a dia.</p><a href="#/painel" className="button primary">Explorar o painel <ArrowRight size={16}/></a></div></section>
    <section className="owner-section plans-section" id="planos"><div className="owner-heading"><p className="eyebrow">PLANOS PARA CADA MOMENTO</p><h2>Escolha o ritmo<br/>do seu negócio.</h2><p>Valores e recursos ilustrativos para conhecer a proposta. Nenhuma cobrança será realizada.</p></div><div className="owner-plans"><article><p className="eyebrow">PARA COMEÇAR</p><h3>Solo</h3><p>Para quem atende por conta própria.</p><div className="owner-price">R$ 39 <small>/ mês</small></div><ul><li><Check/> 1 profissional</li><li><Check/> Agenda e serviços</li><li><Check/> Página pública de reservas</li></ul><a className="button outline" href="#/cadastro">Conhecer demonstração <ArrowRight size={15}/></a></article><article className="featured-plan"><p className="eyebrow">PARA CRESCER</p><h3>Equipe</h3><p>Para organizar toda a barbearia.</p><div className="owner-price">R$ 89 <small>/ mês</small></div><ul><li><Check/> Até 5 profissionais</li><li><Check/> Agenda de toda a equipe</li><li><Check/> Gestão de clientes e serviços</li></ul><a className="button primary" href="#/cadastro">Conhecer demonstração <ArrowRight size={15}/></a></article></div></section>
    <section className="owner-final"><div><h2>Seu próximo passo começa aqui.</h2><p>Conheça a Corteno e descubra uma nova forma de organizar sua barbearia.</p></div><a className="button primary" href="#/cadastro">Criar conta de demonstração <ArrowRight size={16}/></a></section>
  </main><Footer/></div>;
}
function ShopImage({ shop }) {
  const [failed, setFailed] = useState(false);
  const src = shop.image === undefined ? "/images/barbearia-demo.png" : shop.image;
  return <div className="shop-result-image">{src && !failed ? <img src={src} alt={"Interior de " + shop.name} onError={() => setFailed(true)}/> : <span className="shop-image-fallback" role="img" aria-label="Imagem padrão de barbearia"><Scissors size={32}/><small>BARBEARIA</small></span>}</div>;
}
function BarberPortrait({ person, className }) {
  const index = { leo: 0, rafa: 1, dani: 2 }[person.id];
  return <span className={className + (index === undefined ? "" : " has-photo")} style={index === undefined ? undefined : { backgroundPosition: `${index * 50}% center` }} role="img" aria-label={"Foto ilustrativa de " + person.name}>{index === undefined ? identity(person.name) : null}</span>;
}
function Landing({ data }) {
  return (
    <div className="public landing-page">
      <PublicHeader />
      <main>
        <section className="landing-hero">
          <div className="hero-copy">
            <h1>Seu próximo corte<br /><em>começa aqui.</em></h1>
            <p>Encontre uma barbearia, escolha seu horário e siga com o seu dia.</p>
            <div className="row wrap">
              <a className="button primary" href="#/encontrar">Encontrar barbearia <ArrowRight size={18}/></a>
              <a className="button hero-secondary" href="#/para-barbearias">Para sua barbearia</a>
            </div>
          </div>
        </section>
        <div className="search-panel-container"><SearchForm data={data} onSearch={toSearch} /></div>
        <section className="benefit-strip" aria-label="Como funciona">
          <div><Search/><span><strong>Encontre sua barbearia</strong><small>Explore as opções disponíveis.</small></span></div>
          <div><Scissors/><span><strong>Escolha seu serviço</strong><small>Veja duração e valor antes de marcar.</small></span></div>
          <div><CalendarDays/><span><strong>Reserve seu horário</strong><small>Selecione o melhor momento para você.</small></span></div>
          <div><Clock/><span><strong>Organize sua agenda</strong><small>Acompanhe a equipe no painel.</small></span></div>
        </section>
        <section className="landing-services">
          <div className="section-intro"><h2>Seu estilo, seu horário.</h2><p>Escolha o cuidado que procura e encontre uma hora para você.</p></div>
          <div className="landing-service-grid">
            {data.services.map((service, index) => (
              <a className="landing-service" href={"#/barbearia/sete-e-meio?service=" + encodeURIComponent(service.id)} key={service.id}>
                <div className={"service-photo service-photo-" + (index % 3)} aria-hidden="true"><Scissors size={23}/></div>
                <div className="service-copy"><h3>{service.name}</h3><p>{service.minutes} minutos</p><strong>{cash(service.price)}</strong><span>Ver horários <ArrowRight size={15}/></span></div>
              </a>
            ))}
          </div>
          <p className="demo-caption">Serviços e valores ilustrativos da barbearia Sete & Meio.</p>
          <a className="button dark-button" href="#/encontrar">Encontrar barbearia <ArrowRight size={16}/></a>
        </section>
        <section className="landing-management">
          <div className="management-photo" role="img" aria-label="Atendimento em uma barbearia"></div>
          <div className="management-copy"><h2>Uma agenda que<br/><em>trabalha com você.</em></h2><p>Organize atendimentos, equipe e horários em um só lugar. Acompanhe seu dia com clareza e tenha mais tempo para cuidar de cada cliente.</p>
            <div className="management-points"><span><CalendarDays/> Agenda da equipe</span><span><Clock/> Horários disponíveis</span></div>
            <a className="button primary" href="#/painel">Explorar o painel <ArrowRight size={16}/></a>
          </div>
        </section>
        <section className="landing-cta"><div><h2>Um bom corte começa<br/>com tempo bem cuidado.</h2><p>Veja os serviços e encontre um horário para você.</p></div><a className="button dark-button" href="#/encontrar">Encontrar barbearia <ArrowRight size={16}/></a></section>
      </main>
      <Footer />
    </div>
  );
}
function Footer() {
  return (
    <footer className="footer">
      <Logo />
      {dataMode === "mock" && <span>Demonstração com dados fictícios</span>}
      <a href="#/para-barbearias">Para barbearias</a><a href="#/entrar">Entrar</a>
    </footer>
  );
}
function Discover({ data }) {
  const initial = Object.fromEntries(searchParams().entries());
  const [filters, setFilters] = useState({ service: initial.service || "", location: initial.location || "", date: initial.date || "" });
  const [query, setQuery] = useState("");
  const searchText = normalizeSearch(data.shop.name + " " + data.shop.address);
  const locationMatch = !filters.location || searchText.includes(normalizeSearch(filters.location));
  const queryMatch = !query || searchText.includes(normalizeSearch(query));
  const serviceMatch = !filters.service || data.services.some(service => service.id === filters.service);
  const selectedService = data.services.find(service => service.id === filters.service);
  const dateMatch = !filters.date || (filters.date >= today() && filters.date <= offset(today(),29));
  const available = !filters.date || data.services.some(service => (!filters.service || service.id === filters.service) && options(data, filters.date, service.id, "", undefined, true).length > 0);
  const match = locationMatch && queryMatch && serviceMatch && dateMatch && available && data.shop.published;
  const bookingParams = new URLSearchParams();
  if (filters.service) bookingParams.set("service", filters.service);
  if (filters.date) bookingParams.set("date", filters.date);
  const shopUrl = "#/barbearia/sete-e-meio" + (bookingParams.size ? "?" + bookingParams.toString() : "");
  return <div className="public"><PublicHeader/><main className="content narrow discovery">
    <a className="back" href="#/"><ArrowLeft size={16}/> Início</a>
    <h1>Encontre sua próxima barbearia.</h1>
    <p className="lead">Busque pelo serviço e encontre um horário que funciona para você.</p>
    <SearchForm key={JSON.stringify(filters)} data={data} initial={filters} compact onSearch={setFilters}/>
    <label className="search discovery-name"><Search size={20}/><input aria-label="Buscar barbearia ou bairro" value={query} onChange={e=>setQuery(e.target.value)} placeholder="Buscar por nome ou bairro"/></label>
    <div className="results-head"><b>Barbearias disponíveis</b><span>{match ? "1 resultado" : "Nenhum resultado"}</span></div>
    {match ? <a href={shopUrl} className="shop-result">
      <ShopImage shop={data.shop}/>
      <div><span className="result-type">BARBEARIA</span><h2>{data.shop.name}</h2>
        <p><MapPin size={16}/> {data.shop.address}</p><p><Clock size={16}/> {data.shop.open} às {data.shop.close}</p>
        {selectedService && <p><Scissors size={16}/> {selectedService.name} · {selectedService.minutes} min · {cash(selectedService.price)}</p>}
        {filters.date && <p><CalendarDays size={16}/> Horários disponíveis em {dateShort(filters.date)}</p>}
        {data.shop.paused && <p>Reservas online pausadas.</p>}
      </div><span className="round-arrow"><ArrowRight/></span>
    </a> : <div className="empty"><h2>Nenhuma barbearia encontrada</h2><p>Experimente outra região, data ou serviço.</p><button className="button" onClick={()=>{setFilters({service:"",location:"",date:""});setQuery("");}}>Limpar filtros</button></div>}
  </main><Footer/></div>;
}
function Shop({ data, book, setBooking, announce }) {
  const params = searchParams();
  const selectedService = data.services.some(s => s.id === params.get("service")) ? params.get("service") : "";
  const requestedDate = params.get("date");
  const selectedDate = requestedDate && requestedDate >= today() && requestedDate <= offset(today(), 29) ? requestedDate : undefined;
  const [view, setView] = useState("shop");
  const [preferredService, setPreferredService] = useState(selectedService);
  const [preferredBarber, setPreferredBarber] = useState("");
  const [bookingId, setBookingId] = useState(() =>
    sessionStorage.getItem("hora-corte-last"),
  );
  const [existing, setExisting] = useState(null);
  const [confirmCancel, setConfirmCancel] = useState(false);
  const appointment = data.bookings.find((a) => a.id === bookingId);
  const canChange =
    appointment?.status === "scheduled" &&
    dateTime(appointment.date, appointment.time).getTime() >=
      Date.now() + 7200000;
  function submit(form) {
    const result = book(form, existing, true);
    if (result.item) {
      sessionStorage.setItem("hora-corte-last", result.item.id);
      setBookingId(result.item.id);
      setExisting(null);
      setView("receipt");
      window.scrollTo(0, 0);
    }
    return result;
  }
  const current = view === "receipt" && appointment;
  return (
    <div className="public">
      <PublicHeader />
      <main className="content shop-page">
        <a className="back" href="#/encontrar">
          <ArrowLeft size={16} /> Todas as barbearias
        </a>
        <div className="shop-cover">
          <div>
            <p className="eyebrow light">BARBEARIA · SÃO PAULO</p>
            <h1>{data.shop.name}</h1>
            <p>
              <MapPin size={17} /> {data.shop.address}
            </p>
            <p>
              <Clock size={17} /> {data.shop.open} às {data.shop.close}
            </p>
          </div>

        </div>
        <div className="shop-layout">
          <section className="shop-main">
            {view === "shop" ? (
              <>
                <div className="section-heading">
                  <div>
                    <p className="eyebrow">SERVIÇOS</p>
                    <h2>Escolha o seu cuidado.</h2>
                  </div>
                </div>
                <p className="catalog-intro">Conheça os serviços, confira os valores e escolha o cuidado ideal para você.</p>
                <div className="service-catalog">
                  {data.services.map((service) => (
                    <article className="service-tile" key={service.id}>
                      <span className="service-symbol"><Scissors size={19}/></span>
                      <h3>{service.name}</h3>
                      {serviceDescription(service) && <p>{serviceDescription(service)}</p>}
                      <div className="service-facts"><span><Clock size={15}/>{service.minutes} min</span><strong>{cash(service.price)}</strong></div>
                      <Button disabled={!data.shop.published || data.shop.paused} onClick={() => { setExisting(null); setPreferredService(service.id); setPreferredBarber(""); setView("book"); }}>Escolher serviço <ArrowRight size={15}/></Button>
                    </article>
                  ))}
                </div>
                <div className="team-heading"><h2 className="team-title">Quem cuida de você</h2><p>Conheça a equipe e escolha com quem deseja agendar.</p></div>
                <div className="team-catalog">
                  {data.barbers.map((person) => (
                    <article className="team-tile" key={person.id}>
                      <BarberPortrait person={person} className="team-portrait"/>
                      <div className="team-details"><h3>{person.name}</h3><p>{person.bio || "Profissional da equipe"}</p><small><Clock size={14}/> Jornada: {person.hours.join(" às ")}</small></div>
                      <Button disabled={!data.shop.published || data.shop.paused} onClick={() => { setExisting(null); setPreferredBarber(person.id); setView("book"); }}>Escolher profissional <ArrowRight size={15}/></Button>
                    </article>
                  ))}
                </div>
              </>
            ) : current ? (
              <>
                <div className="section-heading">
                  <div>
                    <p className="eyebrow">SUA RESERVA</p>
                    <h2>Horário reservado.</h2>
                  </div>
                  <Status booking={appointment} />
                </div>
                <div className="receipt">
                  <div>
                    <small>SERVIÇO</small>
                    <strong>{appointment.serviceName}</strong>
                  </div>
                  <div>
                    <small>DATA E HORÁRIO</small>
                    <strong>
                      {dateLabel(appointment.date)} · {appointment.time}
                    </strong>
                  </div>
                  <div>
                    <small>PROFISSIONAL</small>
                    <strong>
                      {
                        data.barbers.find((b) => b.id === appointment.barber)
                          ?.name
                      }
                    </strong>
                  </div>
                  <div>
                    <small>VALOR</small>
                    <strong>{cash(appointment.price)}</strong>
                  </div>
                </div>
                <p className="muted">
                  Apresente-se na barbearia no horário combinado.
                </p>
                <div className="row wrap">
                  {canChange && (
                    <>
                      <Button
                        variant="primary"
                        onClick={() => {
                          setExisting(appointment);
                          setView("book");
                        }}
                      >
                        Reagendar
                      </Button>
                      <Button onClick={() => setConfirmCancel(true)}>
                        Cancelar reserva
                      </Button>
                    </>
                  )}
                  {appointment.status === "scheduled" &&
                    dateTime(appointment.date, appointment.time) >
                      new Date() && (
                      <Button onClick={() => setView("reminder")}>
                        <MessageCircle size={16} /> Simular lembrete
                      </Button>
                    )}
                  <Button
                    onClick={() => {
                      setExisting(null);
                      setView("book");
                    }}
                  >
                    Nova reserva
                  </Button>
                </div>
              </>
            ) : view === "reminder" && appointment ? (
              <>
                <p className="eyebrow">LEMBRETE SIMULADO</p>
                <h2>Você mantém seu horário?</h2>
                <div className="message-bubble">
                  Olá, {appointment.name}! Seu{" "}
                  {appointment.serviceName.toLowerCase()} está marcado para{" "}
                  {dateShort(appointment.date)} às {appointment.time}, com{" "}
                  {data.barbers.find((b) => b.id === appointment.barber)?.name}.
                  Você confirma sua presença?
                </div>
                <div className="row wrap">
                  <Button
                    variant="primary"
                    onClick={() => {
                      setBooking(appointment.id, { presence: "confirmed" });
                      setView("receipt");
                      announce("Presença confirmada");
                    }}
                  >
                    Confirmar presença
                  </Button>
                  <Button onClick={() => setConfirmCancel(true)}>
                    Não poderei ir
                  </Button>
                  <Button onClick={() => setView("receipt")}>Voltar</Button>
                </div>
              </>
            ) : view === "book" ? (
              <>
                <div className="section-heading">
                  <div>
                    <p className="eyebrow">AGENDAMENTO</p>
                    <h2>
                      {existing
                        ? "Escolha um novo horário."
                        : "Encontre seu horário."}
                    </h2>
                  </div>
                </div>
                <BookingForm
                  data={data}
                  existing={existing}
                  initialService={preferredService}
                  initialBarber={preferredBarber}
                  initialDate={selectedDate}
                  online
                  onSubmit={submit}
                />
                <Button
                  variant="link"
                  onClick={() => {
                    setExisting(null);
                    setView(appointment ? "receipt" : "shop");
                  }}
                >
                  <ArrowLeft size={16} /> Voltar
                </Button>
              </>
            ) : (
              <Button onClick={() => setView("shop")}>Voltar</Button>
            )}
          </section>
          <aside className="shop-aside">
            <h3>{view === "shop" ? "Seu tempo merece cuidado." : view === "receipt" ? "Sua reserva, em um só lugar." : "Estamos quase lá."}</h3>
            <p>
              Escolha o serviço e veja os horários disponíveis na agenda da
              equipe.
            </p>
            {!data.shop.published || data.shop.paused ? (
              <p>Reservas online pausadas.</p>
            ) : view === "shop" ? (
              <Button
                variant="primary full"
                onClick={() => {
                  setExisting(null);
                  setView("book");
                }}
              >
                Reservar horário <ArrowRight size={17} />
              </Button>
            ) : null}
            {appointment && view !== "receipt" && (
              <Button variant="outline full" onClick={() => setView("receipt")}>
                Ver minha reserva
              </Button>
            )}
            <div className="aside-note">
              <Clock size={17} />
              <span>Cancelamento e reagendamento até 2 horas antes.</span>
            </div>
          </aside>
        </div>
      </main>
      <Footer />
      {confirmCancel && (
        <Modal
          title="Cancelar agendamento?"
          close={() => setConfirmCancel(false)}
        >
          <p>O horário será liberado para outras pessoas.</p>
          <div className="row wrap">
            <Button onClick={() => setConfirmCancel(false)}>
              Manter reserva
            </Button>
            <Button
              variant="danger"
              onClick={() => {
                if (!canChange) {
                  setConfirmCancel(false);
                  announce("Faltam menos de 2 horas. Fale com a barbearia.");
                  return;
                }
                setBooking(appointment.id, { status: "cancelled" });
                setConfirmCancel(false);
                setView("receipt");
                announce("Reserva cancelada");
              }}
            >
              Cancelar agendamento
            </Button>
          </div>
        </Modal>
      )}
    </div>
  );
}
function BookingForm({
  data,
  existing,
  online = false,
  initialDate,
  initialService = "",
  initialBarber = "",
  initialTime = "",
  onSubmit,
}) {
  const [date, setDate] = useState(
    existing?.date || initialDate || offset(today(), 1),
  );
  const [service, setService] = useState(
    existing?.service || initialService || data.services[0]?.id || "",
  );
  const [barber, setBarber] = useState(existing?.barber || initialBarber);
  const [time, setTime] = useState(initialTime);
  const [name, setName] = useState(existing?.name || "");
  const [contact, setContact] = useState(existing?.contact || "");
  const [step, setStep] = useState("choose");
  const [error, setError] = useState("");
  const [assigned, setAssigned] = useState("");
  const [period, setPeriod] = useState("");
  const slots = options(data, date, service, barber, existing?.id, online);
  const unique = [...new Set(slots.map((s) => s.time))];
  const chosen = data.services.find((s) => s.id === service);
  const periodGroups = [["Manhã", unique.filter(t => mins(t) < 720)], ["Tarde", unique.filter(t => mins(t) >= 720 && mins(t) < 1080)], ["Noite", unique.filter(t => mins(t) >= 1080)]].filter(([, list]) => list.length);
  const activePeriod = periodGroups.find(([label]) => label === period) || periodGroups[0];
  const change = (setter) => (e) => {
    setter(e.target.value);
    setTime("");
    setError("");
  };
  function next(e) {
    e.preventDefault();
    if (!time) return setError("Escolha um horário disponível.");
    const slot = slots.find((s) => s.time === time);
    if (!slot) return setError("Escolha um horário disponível.");
    setAssigned(slot.barber);
    setStep("review");
    setError("");
  }
  function finish(e) {
    e.preventDefault();
    if (!name.trim() || (online && contact.replace(/\D/g, "").length < 10)) {
      setError("Informe seu nome e um WhatsApp com DDD.");
      return;
    }
    const result = onSubmit({
      date,
      service,
      barber,
      time,
      assigned,
      name: name.trim(),
      contact: contact.trim(),
    });
    if (result?.error) {
      setError(result.error);
      setTime("");
      setStep("choose");
    }
  }
  return step === "choose" ? (
    <form className="form" onSubmit={next}>
      <fieldset className="booking-choice-section">
        <legend>Escolha o serviço</legend>
        <p className="choice-intro">{existing ? "O serviço da reserva permanece o mesmo." : "Veja o que você precisa e selecione uma opção."}</p>
        <div className="booking-services">
          {data.services.map((item) => (
            <label className={"booking-service-choice" + (service === item.id ? " is-selected" : "")} key={item.id}>
              <input type="radio" name="service" value={item.id} checked={service === item.id} disabled={!!existing} onChange={change(setService)} />
              <span className="choice-top"><span className="service-symbol"><Scissors size={18}/></span><span className="choice-indicator">{service === item.id ? <><Check size={14}/> Selecionado</> : "Selecionar"}</span></span>
              <span className="choice-title">{existing && service === item.id ? existing.serviceName : item.name}</span>
              {serviceDescription(item) && <span className="choice-description">{serviceDescription(item)}</span>}
              <span className="choice-facts"><span><Clock size={15}/>{existing && service === item.id ? existing.minutes : item.minutes} min</span><strong>{cash(existing && service === item.id ? existing.price : item.price)}</strong></span>
            </label>
          ))}
        </div>
      </fieldset>
      <div className="booking-date-row"><label>
        Data do atendimento
        <input aria-label="Data" type="date" required min={today()} max={online ? offset(today(), 29) : undefined} value={date} onChange={change(setDate)}/>
      </label><span>Veja os horários de cada profissional para esta data.</span></div>
      <fieldset className="booking-choice-section">
        <legend>Escolha o profissional</legend>
        <p className="choice-intro">Selecione alguém da equipe ou deixe que a gente encontre um horário.</p>
        <div className="booking-professionals">
          <label className={"professional-choice" + (!barber ? " is-selected" : "")}>
            <input type="radio" name="professional" value="" checked={!barber} onChange={change(setBarber)}/>
            <span className="professional-avatar all"><Users size={20}/></span>
            <span className="professional-copy"><strong>Qualquer profissional</strong><small>{unique.length ? "Veja todas as opções disponíveis" : "Sem horários nesta data"}</small></span>
            <span className="radio-indicator" aria-hidden="true"/>
          </label>
          {data.barbers.map((person) => {
            const count = options(data, date, service, person.id, existing?.id, online).length;
            return <label className={"professional-choice" + (barber === person.id ? " is-selected" : "")} key={person.id}>
              <input type="radio" name="professional" value={person.id} checked={barber === person.id} onChange={change(setBarber)}/>
              <BarberPortrait person={person} className="professional-avatar"/>
              <span className="professional-copy"><strong>{person.name}</strong>{person.bio && <small>{person.bio}</small>}<small>Jornada: {person.hours.join(" às ")} · {count ? count + (count === 1 ? " horário disponível" : " horários disponíveis") : "Sem horários nesta data"}</small></span>
              <span className="radio-indicator" aria-hidden="true"/>
            </label>;
          })}
        </div>
      </fieldset>
      <fieldset>
        <legend>Horários disponíveis</legend>
        {unique.length ? (
          <div className="periods"><p className="choice-intro">Escolha um período e depois selecione o melhor horário.</p><div className="period-tabs" aria-label="Período do dia">{periodGroups.map(([label, list]) => <button type="button" key={label} aria-pressed={activePeriod[0] === label} onClick={() => setPeriod(label)}>{label}<span>{list.length} opções</span></button>)}</div><div className="slots" aria-label={"Horários da " + activePeriod[0].toLowerCase()}>{activePeriod[1].map(t => <button type="button" key={t} aria-pressed={time === t} onClick={() => { setTime(t); setError(""); }}>{t}</button>)}</div>{time && <p className="selected-time"><Check size={16}/> Horário selecionado: <strong>{time}</strong></p>}</div>
        ) : (
          <div className="empty compact">
            Nenhum horário disponível. Escolha outra data ou profissional.
          </div>
        )}
      </fieldset>
      {error && (
        <p className="error" role="alert">
          {error}
        </p>
      )}
      <Button type="submit" variant="primary" disabled={!time}>
        Revisar reserva <ArrowRight size={17} />
      </Button>
    </form>
  ) : (
    <form className="form booking-review" onSubmit={finish}>
      <div className="review-heading"><span className="review-icon"><CalendarDays size={22}/></span><div><h3>Confira os detalhes</h3><p>Revise sua escolha antes de confirmar.</p></div></div>
      <div className="review">
        <div>
          <small>SERVIÇO</small>
          <strong>
            {existing?.serviceName || chosen?.name} ·{" "}
            {existing?.minutes || chosen?.minutes} min
          </strong>
        </div>
        <div>
          <small>QUANDO</small>
          <strong>
            {dateLabel(date)} · {time}
          </strong>
        </div>
        <div>
          <small>PROFISSIONAL</small>
          <strong>{data.barbers.find((b) => b.id === assigned)?.name}</strong>
        </div>
        <div>
          <small>VALOR</small>
          <strong>{cash(existing?.price ?? chosen?.price)}</strong>
        </div>
      </div>
      {!existing && (
        <div className="two">
          <label>
            Seu nome
            <input
              required
              value={name}
              onChange={(e) => setName(e.target.value)}
              maxLength="100"
              autoComplete="name"
            />
          </label>
          <label>
            WhatsApp com DDD
            <input
              required={online}
              inputMode="tel"
              value={contact}
              onChange={(e) => setContact(e.target.value)}
              placeholder="(11) 99999-9999"
              autoComplete="tel"
            />
          </label>
        </div>
      )}
      <p className="muted">
        Seu horário será reservado ao confirmar. Cancelamentos e reagendamentos
        até 2 horas antes.
      </p>
      {error && (
        <p className="error" role="alert">
          {error}
        </p>
      )}
      <div className="row wrap">
        <Button variant="primary" type="submit">
          {existing ? "Confirmar reagendamento" : "Confirmar agendamento"}
        </Button>
        <Button onClick={() => setStep("choose")}>Alterar escolha</Button>
      </div>
    </form>
  );
}

const tabs = [
  ["agenda", "Agenda", CalendarDays],
  ["clientes", "Clientes", Users],
  ["equipe", "Equipe", Users],
  ["servicos", "Serviços", Scissors],
  ["configuracoes", "Configurações", Settings],
  ["assinatura", "Assinatura", WalletCards],
];
function Dashboard({
  data,
  save,
  book,
  setBooking,
  announce,
  dialog,
  setDialog,
}) {
  const [tab, setTab] = useState("agenda");
  const [day, setDay] = useState(today());
  const [professional, setProfessional] = useState("");
  const [layout, setLayout] = useState(() =>
    matchMedia("(max-width: 700px)").matches ? "list" : "timeline",
  );
  const [menu, setMenu] = useState(false);
  const selected = dialog?.id && data.bookings.find((a) => a.id === dialog.id);
  function close() {
    setDialog(null);
  }
  function finishBooking(f, existing) {
    const r = book(f, existing, false);
    if (r.item) {
      setDay(r.item.date);
      close();
      announce(existing ? "Agendamento alterado" : "Agendamento criado");
    }
    return r;
  }
  function patch(id, change, message) {
    setBooking(id, change);
    close();
    announce(message);
  }
  const active = data.bookings.filter(
    (a) => a.date === day && !["cancelled", "missed"].includes(a.status),
  );
  const visible = data.barbers.filter(
    (b) => !professional || b.id === professional,
  );
  const profile = data.shop;
  return (
    <div className="app-shell">
      {menu && (
        <button
          className="menu-scrim"
          aria-label="Fechar menu"
          onClick={() => setMenu(false)}
        />
      )}
      <aside className={"side " + (menu ? "open" : "")}>
        <Logo />
        <div className="side-shop">
          <span className="avatar">{identity(profile.name)}</span>
          <div>
            <b>{profile.name}</b>
            <small>Painel da barbearia</small>
          </div>
        </div>
        <nav>
          {tabs.map(([key, label, Icon]) => (
            <button
              key={key}
              className={tab === key ? "active" : ""}
              onClick={() => {
                setTab(key);
                setMenu(false);
              }}
            >
              <Icon size={19} />
              {label}
            </button>
          ))}
        </nav>
        <div className="side-bottom">Ambiente de demonstração</div>
      </aside>
      <main className="app-main">
        <header className="app-top">
          <button
            className="icon-button mobile-menu"
            aria-label="Abrir menu"
            onClick={() => setMenu(!menu)}
          >
            <Menu />
          </button>
          <span>
            {profile.name} <ChevronRight size={14} />{" "}
            <b>{tabs.find((t) => t[0] === tab)[1]}</b>
          </span>
          <ThemeToggle/>
          <a className="button outline" href="#/barbearia/sete-e-meio">
            Página pública <ExternalLink size={15} />
          </a>
        </header>
        {tab === "agenda" && (
          <>
            <div className="page-heading">
              <div>
                <p className="eyebrow">SUA BARBEARIA EM DIA</p>
                <h1>Agenda</h1>
                <p>{dateLabel(day)}</p>
              </div>
              <div className="row wrap">
                <Button onClick={() => setDialog({ kind: "block" })}>
                  <Clock size={17} /> Bloquear horário
                </Button>
                <Button
                  variant="primary"
                  onClick={() => setDialog({ kind: "new" })}
                >
                  <Plus size={18} /> Novo agendamento
                </Button>
              </div>
            </div>
            <div className="stats">
              <div>
                <span>Atendimentos</span>
                <strong>{active.length}</strong>
              </div>
              <div>
                <span>Presenças confirmadas</span>
                <strong>
                  {active.filter((a) => a.presence === "confirmed").length}
                </strong>
              </div>
              <div>
                <span>Valor dos serviços</span>
                <strong>{cash(active.reduce((n, a) => n + a.price, 0))}</strong>
              </div>
            </div>
            <section className="agenda-panel">
              <div className="agenda-toolbar">
                <div className="row">
                  <button
                    className="icon-button"
                    aria-label="Dia anterior"
                    onClick={() => setDay(offset(day, -1))}
                  >
                    <ChevronLeft />
                  </button>
                  <Button onClick={() => setDay(today())}>Hoje</Button>
                  <button
                    className="icon-button"
                    aria-label="Próximo dia"
                    onClick={() => setDay(offset(day, 1))}
                  >
                    <ChevronRight />
                  </button>
                  <input
                    aria-label="Data da agenda"
                    type="date"
                    value={day}
                    onChange={(e) => e.target.value && setDay(e.target.value)}
                  />
                </div>
                <div className="row">
                  <Select
                    aria-label="Filtrar profissional"
                    value={professional}
                    onChange={(e) => setProfessional(e.target.value)}
                  >
                    <option value="">Toda a equipe</option>
                    {data.barbers.map((b) => (
                      <option key={b.id} value={b.id}>
                        {b.name}
                      </option>
                    ))}
                  </Select>
                  <div className="segmented">
                    <button
                      aria-pressed={layout === "timeline"}
                      onClick={() => setLayout("timeline")}
                    >
                      Régua
                    </button>
                    <button
                      aria-pressed={layout === "list"}
                      onClick={() => setLayout("list")}
                    >
                      Lista
                    </button>
                  </div>
                </div>
              </div>
              <div className="week">
                {Array.from({ length: 7 }, (_, i) => {
                  const d = offset(day, i - ((dateAt(day).getDay() + 6) % 7));
                  return (
                    <button
                      key={d}
                      aria-pressed={d === day}
                      onClick={() => setDay(d)}
                    >
                      <small>
                        {dateAt(d)
                          .toLocaleDateString("pt-BR", { weekday: "short" })
                          .replace(".", "")}
                      </small>
                      <b>{dateAt(d).getDate()}</b>
                    </button>
                  );
                })}
              </div>
              {layout === "timeline" ? (
                <Timeline
                  data={data}
                  day={day}
                  barbers={visible}
                  onDetail={(a) => setDialog({ kind: "detail", id: a.id })}
                  onBook={(b, t) =>
                    setDialog({ kind: "new", barber: b, time: t })
                  }
                />
              ) : (
                <div className="agenda-list">
                  {visible.map((b) => {
                    const items = active
                      .filter((a) => a.barber === b.id)
                      .sort((a, c) => a.time.localeCompare(c.time));
                    return (
                      <section key={b.id}>
                        <h3>
                          <span className="avatar">{identity(b.name)}</span>
                          {b.name}
                          <small>{items.length} atendimentos</small>
                        </h3>
                        {items.length ? (
                          items.map((a) => (
                            <button
                              className="list-appointment"
                              key={a.id}
                              onClick={() =>
                                setDialog({ kind: "detail", id: a.id })
                              }
                            >
                              <strong>{a.time}</strong>
                              <span>
                                <b>{a.name}</b>
                                <small>
                                  {a.serviceName} · {a.minutes} min
                                </small>
                              </span>
                              <Status booking={a} />
                              <ChevronRight size={18} />
                            </button>
                          ))
                        ) : (
                          <p className="muted">Nenhum atendimento neste dia.</p>
                        )}
                      </section>
                    );
                  })}
                </div>
              )}
              {data.blocks.some((b) => b.date === day) && (
                <div className="history-row">
                  <b>Bloqueios</b>
                  {data.blocks
                    .filter((b) => b.date === day)
                    .map((b) => (
                      <button
                        key={b.id}
                        onClick={() => setDialog({ kind: "unblock", item: b })}
                      >
                        {b.start}–{b.end} · {b.reason} · Remover
                      </button>
                    ))}
                </div>
              )}
              {data.bookings.some(
                (a) =>
                  a.date === day && ["cancelled", "missed"].includes(a.status),
              ) && (
                <div className="history-row">
                  <b>Cancelados e faltas</b>
                  {data.bookings
                    .filter(
                      (a) =>
                        a.date === day &&
                        ["cancelled", "missed"].includes(a.status),
                    )
                    .map((a) => (
                      <button
                        key={a.id}
                        onClick={() => setDialog({ kind: "detail", id: a.id })}
                      >
                        {a.time} · {a.name} · {stateName[a.status]}
                      </button>
                    ))}
                </div>
              )}
            </section>
          </>
        )}
        {tab === "clientes" && <Customers data={data} />}
        {tab === "equipe" && (
          <>
            <PageHeading
              title="Equipe"
              text="Profissionais e jornadas da sua barbearia."
            >
              <Button
                variant="primary"
                onClick={() => setDialog({ kind: "barber" })}
              >
                <Plus size={17} /> Adicionar profissional
              </Button>
            </PageHeading>
            <div className="table-card">
              <div className="table-head">
                <span>PROFISSIONAL</span>
                <span>JORNADA</span>
                <span></span>
              </div>
              {data.barbers.map((b) => (
                <div className="table-row" key={b.id}>
                  <div className="person">
                    <span className="avatar">{identity(b.name)}</span>
                    <div>
                      <b>{b.name}</b>
                      <small>Profissional ativo</small>
                    </div>
                  </div>
                  <span>{b.hours.join(" às ")}</span>
                  <Button
                    onClick={() => setDialog({ kind: "barber", item: b })}
                  >
                    Editar
                  </Button>
                </div>
              ))}
            </div>
          </>
        )}
        {tab === "servicos" && (
          <>
            <PageHeading
              title="Serviços"
              text="Seu catálogo e a duração de cada atendimento."
            >
              <Button
                variant="primary"
                onClick={() => setDialog({ kind: "service" })}
              >
                <Plus size={17} /> Novo serviço
              </Button>
            </PageHeading>
            <div className="table-card">
              <div className="table-head">
                <span>SERVIÇO</span>
                <span>DURAÇÃO</span>
                <span>VALOR</span>
                <span></span>
              </div>
              {data.services.map((s) => (
                <div className="table-row service-row" key={s.id}>
                  <b>{s.name}</b>
                  <span>{s.minutes} min</span>
                  <strong>{cash(s.price)}</strong>
                  <Button
                    onClick={() => setDialog({ kind: "service", item: s })}
                  >
                    Editar
                  </Button>
                </div>
              ))}
            </div>
          </>
        )}
        {tab === "configuracoes" && (
          <>
            <PageHeading
              title="Configurações"
              text="Perfil público, expediente e lembretes."
            />
            <div className="settings-grid">
              <form
                className="panel form"
                onSubmit={(e) => {
                  e.preventDefault();
                  const f = new FormData(e.currentTarget);
                  if (f.get("open") >= f.get("close"))
                    return announce("O fechamento deve ser após a abertura.");
                  if (!f.get("name").trim() || !f.get("address").trim())
                    return announce("Informe o nome e o endereço.");
                  if (
                    data.bookings.some(
                      (a) =>
                        a.date >= today() &&
                        !["cancelled", "missed", "done"].includes(a.status) &&
                        (a.time < f.get("open") ||
                          mins(a.time) + a.minutes > mins(f.get("close"))),
                    )
                  )
                    return announce(
                      "Resolva os agendamentos afetados antes de alterar o expediente.",
                    );
                  save((d) => ({
                    ...d,
                    shop: {
                      ...d.shop,
                      name: f.get("name").trim(),
                      address: f.get("address").trim(),
                      open: f.get("open"),
                      close: f.get("close"),
                      published: f.has("published"),
                      paused: f.has("paused"),
                    },
                  }));
                  announce("Configurações salvas");
                }}
              >
                <h2>Dados da barbearia</h2>
                <label>
                  Nome
                  <input name="name" required defaultValue={profile.name} />
                </label>
                <label>
                  Endereço
                  <input
                    name="address"
                    required
                    defaultValue={profile.address}
                  />
                </label>
                <div className="two">
                  <label>
                    Abertura
                    <input
                      name="open"
                      type="time"
                      required
                      defaultValue={profile.open}
                    />
                  </label>
                  <label>
                    Fechamento
                    <input
                      name="close"
                      type="time"
                      required
                      defaultValue={profile.close}
                    />
                  </label>
                </div>
                <label className="checkbox">
                  <input
                    type="checkbox"
                    name="published"
                    defaultChecked={profile.published}
                  />{" "}
                  Página publicada
                </label>
                <label className="checkbox">
                  <input
                    type="checkbox"
                    name="paused"
                    defaultChecked={profile.paused}
                  />{" "}
                  Pausar novas reservas online
                </label>
                <Button variant="primary" type="submit">
                  Salvar alterações
                </Button>
              </form>
              <form
                className="panel form"
                onSubmit={(e) => {
                  e.preventDefault();
                  const f = new FormData(e.currentTarget);
                  save((d) => ({
                    ...d,
                    reminder: {
                      enabled: f.has("enabled"),
                      minutes: Number(f.get("minutes")),
                    },
                  }));
                  announce("Lembretes atualizados");
                }}
              >
                <h2>Lembretes de agendamento</h2>
                <p className="muted">
                  Configure quando a mensagem simulada deve ser enviada antes do
                  atendimento.
                </p>
                <label className="checkbox">
                  <input
                    type="checkbox"
                    name="enabled"
                    defaultChecked={data.reminder.enabled}
                  />{" "}
                  Ativar lembretes
                </label>
                <label>
                  Enviar com antecedência de
                  <Select name="minutes" defaultValue={data.reminder.minutes}>
                    <option value="30">30 minutos</option>
                    <option value="60">1 hora</option>
                    <option value="120">2 horas</option>
                    <option value="1440">24 horas</option>
                  </Select>
                </label>
                <div className="info">
                  <MessageCircle size={18} />
                  <span>
                    Mensagem de WhatsApp simulada para esta demonstração.
                  </span>
                </div>
                <Button variant="primary" type="submit">
                  Salvar lembretes
                </Button>
              </form>
            </div>
          </>
        )}
        {tab === "assinatura" && (
          <>
            <PageHeading
              title="Assinatura"
              text="Acompanhe seu plano e compare as opções."
            />
            <div className="plan-current">
              <div>
                <p className="eyebrow">PLANO ATUAL</p>
                <h2>{data.plan}</h2>
                <p>
                  {data.ending
                    ? "Cancelamento programado ao final do período simulado."
                    : "Renovação ativa na demonstração."}
                </p>
              </div>
              <Button onClick={() => setDialog({ kind: "subscription" })}>
                {data.ending ? "Reativar renovação" : "Cancelar renovação"}
              </Button>
            </div>
            <div className="plans">
              {[
                ["Solo", 39, "1 profissional"],
                ["Equipe", 89, "Até 5 profissionais"],
              ].map(([name, price, limit]) => (
                <article className="panel" key={name}>
                  <div className="row space">
                    <h2>{name}</h2>
                    {data.plan === name && (
                      <span className="badge confirmed">Atual</span>
                    )}
                  </div>
                  <p className="plan-price">
                    {cash(price)} <small>/ mês</small>
                  </p>
                  <p className="muted">{limit} · 1 unidade</p>
                  <ul>
                    <li>Agenda e página pública</li>
                    <li>Serviços e clientes</li>
                    {name === "Equipe" && <li>Lembretes e acesso da equipe</li>}
                  </ul>
                  <Button
                    variant={data.plan === name ? "outline" : "primary"}
                    disabled={data.plan === name}
                    onClick={() => {
                      if (name === "Solo" && data.barbers.length > 1)
                        return announce(
                          "O plano Solo permite apenas 1 profissional.",
                        );
                      save((d) => ({ ...d, plan: name, ending: false }));
                      announce("Plano alterado na demonstração");
                    }}
                  >
                    {data.plan === name ? "Plano atual" : "Simular contratação"}
                  </Button>
                </article>
              ))}
            </div>
            <p className="muted plan-disclaimer">
              Valores ilustrativos. Nenhuma cobrança será realizada.
            </p>
          </>
        )}
      </main>
      {dialog && (
        <Modal
          title={
            selected
              ? selected.name
              : {
                  new: "Novo agendamento",
                  block: "Bloquear horário",
                  barber: "Profissional",
                  service: "Serviço",
                  subscription: "Assinatura",
                  unblock: "Remover bloqueio",
                }[dialog.kind]
          }
          close={close}
        >
          {dialog.kind === "new" && (
            <BookingForm
              data={data}
              initialDate={day}
              initialBarber={dialog.barber || professional}
              initialTime={dialog.time}
              onSubmit={(f) => finishBooking(f)}
            />
          )}
          {dialog.kind === "move" && selected && (
            <BookingForm
              data={data}
              existing={selected}
              onSubmit={(f) => finishBooking(f, selected)}
            />
          )}
          {dialog.kind === "detail" && selected && (
            <>
              <Status booking={selected} />
              <div className="detail-grid">
                <div>
                  <small>SERVIÇO</small>
                  <strong>
                    {selected.serviceName} · {selected.minutes} min
                  </strong>
                </div>
                <div>
                  <small>HORÁRIO</small>
                  <strong>
                    {dateLabel(selected.date)} · {selected.time}
                  </strong>
                </div>
                <div>
                  <small>PROFISSIONAL</small>
                  <strong>
                    {data.barbers.find((b) => b.id === selected.barber)?.name}
                  </strong>
                </div>
                <div>
                  <small>CONTATO</small>
                  <strong>{selected.contact || "Não informado"}</strong>
                </div>
                <div>
                  <small>VALOR</small>
                  <strong>{cash(selected.price)}</strong>
                </div>
              </div>
              <div className="row wrap">
                {selected.status === "scheduled" && (
                  <>
                    {dateTime(selected.date, selected.time) <= new Date() && (
                      <Button
                        variant="primary"
                        onClick={() =>
                          patch(
                            selected.id,
                            { status: "progress" },
                            "Atendimento iniciado",
                          )
                        }
                      >
                        Iniciar atendimento
                      </Button>
                    )}
                    {dateTime(selected.date, selected.time) > new Date() && (
                      <Button
                        onClick={() =>
                          setDialog({ kind: "move", id: selected.id })
                        }
                      >
                        Reagendar
                      </Button>
                    )}
                    {dateTime(selected.date, selected.time).getTime() +
                      600000 <=
                      Date.now() && (
                      <Button
                        onClick={() =>
                          patch(
                            selected.id,
                            { status: "missed" },
                            "Falta registrada",
                          )
                        }
                      >
                        Registrar falta
                      </Button>
                    )}
                    <Button
                      variant="danger"
                      onClick={() =>
                        setDialog({ kind: "cancel", id: selected.id })
                      }
                    >
                      Cancelar
                    </Button>
                  </>
                )}
                {selected.status === "progress" && (
                  <Button
                    variant="primary"
                    onClick={() =>
                      patch(
                        selected.id,
                        { status: "done" },
                        "Atendimento concluído",
                      )
                    }
                  >
                    Concluir atendimento
                  </Button>
                )}
              </div>
            </>
          )}
          {dialog.kind === "cancel" && selected && (
            <>
              <p>O horário de {selected.name} ficará disponível novamente.</p>
              <div className="row wrap">
                <Button
                  onClick={() => setDialog({ kind: "detail", id: selected.id })}
                >
                  Voltar
                </Button>
                <Button
                  variant="danger"
                  onClick={() =>
                    patch(
                      selected.id,
                      { status: "cancelled" },
                      "Agendamento cancelado",
                    )
                  }
                >
                  Confirmar cancelamento
                </Button>
              </div>
            </>
          )}
          {dialog.kind === "unblock" && (
            <>
              <p>
                O período bloqueado será liberado conforme a jornada e os
                agendamentos existentes.
              </p>
              <div className="row wrap">
                <Button onClick={close}>Voltar</Button>
                <Button
                  variant="primary"
                  onClick={() => {
                    save((d) => ({
                      ...d,
                      blocks: d.blocks.filter((b) => b.id !== dialog.item.id),
                    }));
                    close();
                    announce("Bloqueio removido");
                  }}
                >
                  Remover bloqueio
                </Button>
              </div>
            </>
          )}
          {dialog.kind === "block" && (
            <BlockForm
              data={data}
              day={day}
              onSave={(block) => {
                save((d) => ({ ...d, blocks: [...d.blocks, block] }));
                close();
                announce("Horário bloqueado");
              }}
            />
          )}
          {dialog.kind === "barber" && (
            <EditForm
              kind="barber"
              item={dialog.item}
              onSave={(item) => {
                if (
                  !dialog.item &&
                  data.barbers.length >= (data.plan === "Solo" ? 1 : 5)
                )
                  return "O plano atingiu o limite de profissionais.";
                if (
                  dialog.item &&
                  data.bookings.some(
                    (a) =>
                      a.barber === item.id &&
                      a.date >= today() &&
                      !["cancelled", "missed", "done"].includes(a.status) &&
                      (a.time < item.hours[0] ||
                        mins(a.time) + a.minutes > mins(item.hours[1])),
                  )
                )
                  return "Resolva os agendamentos afetados antes de alterar a jornada.";
                save((d) => ({
                  ...d,
                  barbers: dialog.item
                    ? d.barbers.map((b) => (b.id === item.id ? item : b))
                    : [...d.barbers, item],
                }));
                close();
                announce("Profissional salvo");
              }}
            />
          )}
          {dialog.kind === "service" && (
            <EditForm
              kind="service"
              item={dialog.item}
              onSave={(item) => {
                save((d) => ({
                  ...d,
                  services: dialog.item
                    ? d.services.map((s) => (s.id === item.id ? item : s))
                    : [...d.services, item],
                }));
                close();
                announce("Serviço salvo");
              }}
            />
          )}
          {dialog.kind === "subscription" && (
            <>
              <p>
                {data.ending
                  ? "A renovação voltará a ficar ativa."
                  : "O acesso permanece até o fim do período simulado."}
              </p>
              <Button
                variant="primary"
                onClick={() => {
                  save((d) => ({ ...d, ending: !d.ending }));
                  close();
                  announce("Assinatura atualizada");
                }}
              >
                Confirmar
              </Button>
            </>
          )}
        </Modal>
      )}
    </div>
  );
}
function PageHeading({ title, text, children }) {
  return (
    <div className="page-heading">
      <div>
        <h1>{title}</h1>
        <p>{text}</p>
      </div>
      {children}
    </div>
  );
}
function Customers({ data }) {
  const [q, setQ] = useState("");
  const clients = Object.values(
    data.bookings.reduce((acc, a) => {
      const key = (a.contact || a.name).toLowerCase();
      acc[key] ??= { name: a.name, contact: a.contact, visits: 0, last: "" };
      acc[key].visits++;
      if (a.date > acc[key].last) acc[key].last = a.date;
      return acc;
    }, {}),
  ).filter((c) =>
    (c.name + " " + (c.contact || "")).toLowerCase().includes(q.toLowerCase()),
  );
  return (
    <>
      <PageHeading
        title="Clientes"
        text="Pessoas que já passaram pela sua agenda."
      />
      <label className="search compact-search">
        <Search size={18} />
        <input
          aria-label="Buscar cliente"
          placeholder="Buscar cliente"
          value={q}
          onChange={(e) => setQ(e.target.value)}
        />
      </label>
      <div className="table-card">
        {clients.length ? (
          clients.map((c) => (
            <div className="table-row" key={c.name + c.contact}>
              <div className="person">
                <span className="avatar">{identity(c.name)}</span>
                <div>
                  <b>{c.name}</b>
                  <small>{c.contact || "Contato não informado"}</small>
                </div>
              </div>
              <span>{c.visits} reserva(s)</span>
              <span>{dateShort(c.last)}</span>
            </div>
          ))
        ) : (
          <div className="empty">Nenhum cliente encontrado.</div>
        )}
      </div>
    </>
  );
}
function Timeline({ data, day, barbers, onDetail, onBook }) {
  const start = mins(data.shop.open),
    end = mins(data.shop.close),
    span = end - start;
  const now = new Date();
  const nowMinute = now.getHours() * 60 + now.getMinutes();
  const pct = (n) => ((n - start) / span) * 100;
  if (span <= 0)
    return <div className="empty">Confira o expediente em Configurações.</div>;
  return (
    <div className="timeline-scroll">
      <div className="timeline" style={{ minWidth: Math.max(720, span * 1.3) }}>
        <div className="timeline-head">
          <span>PROFISSIONAL</span>
          <div className="time-axis">
            {Array.from({ length: Math.floor(span / 60) + 1 }, (_, i) => (
              <span key={i} style={{ left: pct(start + i * 60) + "%" }}>
                {clock(start + i * 60)}
              </span>
            ))}
          </div>
        </div>
        {barbers.map((b) => {
          const appointments = data.bookings.filter(
            (a) =>
              a.date === day &&
              a.barber === b.id &&
              !["cancelled", "missed"].includes(a.status),
          );
          const blocks = data.blocks.filter(
            (x) => x.date === day && (!x.barber || x.barber === b.id),
          );
          const occupied = [
            ...appointments.map((a) => [
              mins(a.time),
              mins(a.time) + a.minutes,
            ]),
            ...blocks.map((x) => [mins(x.start), mins(x.end)]),
          ].sort((a, c) => a[0] - c[0]);
          const from = Math.max(start, mins(b.hours[0])),
            to = Math.min(end, mins(b.hours[1]));
          let cursor = from;
          const free = [];
          for (const [s, e] of occupied) {
            if (s > cursor) free.push([cursor, Math.min(s, to)]);
            cursor = Math.max(cursor, e);
          }
          if (cursor < to) free.push([cursor, to]);
          return (
            <div className="timeline-row" key={b.id}>
              <div className="timeline-person">
                <span className="avatar">{identity(b.name)}</span>
                <div>
                  <b>{b.name}</b>
                  <small>{b.hours.join("–")}</small>
                </div>
              </div>
              <div className="track">
                {free
                  .filter(([s, e]) => e - s >= 15)
                  .map(([s, e]) => (
                    <button
                      className="free"
                      key={s}
                      style={{
                        left: pct(s) + "%",
                        width: ((e - s) / span) * 100 + "%",
                      }}
                      onClick={() => onBook(b.id, clock(s))}
                    >
                      <span>{e - s} min livre</span>
                      <small>
                        {data.services
                          .filter((x) => x.minutes <= e - s)
                          .map((x) => x.name)
                          .join(" · ") || "Intervalo livre"}
                      </small>
                    </button>
                  ))}
                {blocks
                  .filter((x) => mins(x.end) > start && mins(x.start) < end)
                  .map((x) => (
                    <div
                      className="break"
                      key={x.id}
                      style={{
                        left: pct(Math.max(start, mins(x.start))) + "%",
                        width:
                          ((Math.min(end, mins(x.end)) -
                            Math.max(start, mins(x.start))) /
                            span) *
                            100 +
                          "%",
                      }}
                    >
                      {x.reason}
                    </div>
                  ))}
                {appointments.map((a) => (
                  <button
                    className="appointment"
                    key={a.id}
                    style={{
                      left: pct(mins(a.time)) + "%",
                      width:
                        Math.max(
                          0,
                          ((Math.min(end, mins(a.time) + a.minutes) -
                            Math.max(start, mins(a.time))) /
                            span) *
                            100,
                        ) + "%",
                    }}
                    onClick={() => onDetail(a)}
                    aria-label={
                      a.time +
                      ", " +
                      a.name +
                      ", " +
                      a.serviceName +
                      ", " +
                      stateName[a.status]
                    }
                  >
                    <b>
                      {a.time} · {a.name}
                    </b>
                    <small>
                      {a.presence === "confirmed"
                        ? "Confirmado"
                        : a.serviceName}
                    </small>
                  </button>
                ))}
                {day === today() && nowMinute >= start && nowMinute <= end && (
                  <div
                    className="now-line"
                    style={{ left: pct(nowMinute) + "%" }}
                    aria-label="Horário atual"
                  />
                )}
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}
function BlockForm({ data, day, onSave }) {
  const [error, setError] = useState("");
  return (
    <form
      className="form"
      onSubmit={(e) => {
        e.preventDefault();
        const f = new FormData(e.currentTarget);
        const b = {
          id: uid(),
          date: f.get("date"),
          barber: f.get("barber"),
          start: f.get("start"),
          end: f.get("end"),
          reason: f.get("reason").trim(),
        };
        if (b.end <= b.start || !b.reason)
          return setError("Confira o motivo e o intervalo.");
        if (
          data.bookings.some(
            (a) =>
              a.date === b.date &&
              (!b.barber || a.barber === b.barber) &&
              !["cancelled", "missed"].includes(a.status) &&
              a.time < b.end &&
              mins(a.time) + a.minutes > mins(b.start),
          )
        )
          return setError(
            "Há um atendimento nesse período. Resolva a reserva primeiro.",
          );
        onSave(b);
      }}
    >
      <label>
        Profissional
        <Select name="barber">
          <option value="">Toda a equipe</option>
          {data.barbers.map((b) => (
            <option key={b.id} value={b.id}>
              {b.name}
            </option>
          ))}
        </Select>
      </label>
      <label>
        Data
        <input
          name="date"
          type="date"
          defaultValue={day}
          min={today()}
          required
        />
      </label>
      <div className="two">
        <label>
          Início
          <input type="time" name="start" required />
        </label>
        <label>
          Fim
          <input type="time" name="end" required />
        </label>
      </div>
      <label>
        Motivo
        <input
          name="reason"
          placeholder="Ex. intervalo ou folga"
          required
          maxLength="80"
        />
      </label>
      {error && (
        <p role="alert" className="error">
          {error}
        </p>
      )}
      <Button variant="primary" type="submit">
        Bloquear horário
      </Button>
    </form>
  );
}
function EditForm({ kind, item, onSave }) {
  const [error, setError] = useState("");
  return (
    <form
      className="form"
      onSubmit={(e) => {
        e.preventDefault();
        const f = new FormData(e.currentTarget);
        const name = f.get("name").trim();
        if (!name) return setError("Informe o nome.");
        let value;
        if (kind === "barber") {
          if (f.get("start") >= f.get("end"))
            return setError("O fim deve ser depois do início.");
          value = {
            id: item?.id || uid(),
            name,
            color: item?.color || "teal",
            bio: f.get("bio").trim(),
            hours: [f.get("start"), f.get("end")],
          };
        } else
          value = {
            id: item?.id || uid(),
            name,
            minutes: Number(f.get("minutes")),
            price: Number(f.get("price")),
            description: f.get("description").trim(),
          };
        setError(onSave(value) || "");
      }}
    >
      <label>
        Nome
        <input name="name" required maxLength="100" defaultValue={item?.name} />
      </label>
      {kind === "barber" ? (
        <div className="two">
          <label>
            Início da jornada
            <input
              name="start"
              type="time"
              required
              defaultValue={item?.hours[0] || "09:00"}
            />
          </label>
          <label>
            Fim da jornada
            <input
              name="end"
              type="time"
              required
              defaultValue={item?.hours[1] || "18:00"}
            />
          </label>
        </div>
      ) : (
        <div className="two">
          <label>
            Duração em minutos
            <input
              name="minutes"
              type="number"
              min="5"
              max="360"
              required
              defaultValue={item?.minutes || 30}
            />
          </label>
          <label>
            Preço em reais
            <input
              name="price"
              type="number"
              min="0"
              max="10000"
              step=".01"
              required
              defaultValue={item?.price ?? 55}
            />
          </label>
        </div>
      )}
      {kind === "barber" && <label>Apresentação do profissional <textarea name="bio" maxLength="160" rows="3" defaultValue={item?.bio || ""} placeholder="Conte um pouco sobre o profissional" /><small className="field-hint">Opcional. Aparece na seleção da equipe.</small></label>}
      {kind === "service" && <label>Descrição do serviço <textarea name="description" maxLength="160" rows="3" defaultValue={item ? serviceDescription(item) : ""} placeholder="Descreva o que o atendimento inclui" /><small className="field-hint">Opcional. Aparece para os clientes ao escolherem o serviço.</small></label>}
      {error && (
        <p className="error" role="alert">
          {error}
        </p>
      )}
      <Button variant="primary" type="submit">
        Salvar
      </Button>
    </form>
  );
}
function App() {
  const [theme, setTheme] = useState(() => localStorage.getItem("barberloop-theme") || "light");
  useEffect(() => { document.documentElement.dataset.theme = theme; localStorage.setItem("barberloop-theme", theme); }, [theme]);
  if (dataMode === "mock") return <DemoApp/>;
  return <ThemeContext.Provider value={{theme,setTheme}}><RealApp Header={PublicHeader} Footer={Footer} Logo={Logo} ThemeToggle={ThemeToggle}/></ThemeContext.Provider>;
}
createRoot(document.getElementById("root")).render(<App />);
