import { useState, type ComponentType } from "react";
import { NavLink, Outlet, Link, useLocation, useNavigate } from "react-router-dom";
import { GraduationCap, LayoutDashboard, Building2, Menu, X, LogOut, Bell, Settings, CalendarDays, BookOpen, Layers, BookMarked, Network, Shield, CalendarRange, ScrollText, Search, ChevronsUpDown, UsersRound } from "lucide-react";
import { session } from "@/auth/session";

type Item = { to:string; label:string; permission:string; icon:ComponentType<{size?:number;strokeWidth?:number}> };
const schoolItems:Item[] = [
  {to:"/dashboard",label:"Dashboard",permission:"School.ViewDashboard",icon:LayoutDashboard},
  {to:"/campuses",label:"Campuses",permission:"Campus.View",icon:Building2},
  {to:"/academic-years",label:"Academic years",permission:"AcademicYear.View",icon:CalendarDays},
  {to:"/classes",label:"Classes & grades",permission:"Class.View",icon:BookOpen},
  {to:"/sections",label:"Sections",permission:"Section.View",icon:Layers},
  {to:"/subjects",label:"Subjects",permission:"Subject.View",icon:BookMarked},
  {to:"/departments",label:"Departments",permission:"Department.View",icon:Network},
  {to:"/houses",label:"Houses",permission:"House.View",icon:Shield},
  {to:"/calendar",label:"Calendar",permission:"Calendar.View",icon:CalendarRange},
  {to:"/students",label:"Students",permission:"Student.View",icon:UsersRound},
];
const titles:Record<string,string> = {dashboard:"Dashboard",students:"Students",campuses:"Campuses","academic-years":"Academic years",classes:"Classes & grades",sections:"Sections",subjects:"Subjects",departments:"Departments",houses:"Houses",calendar:"Calendar","audit-logs":"Audit logs",settings:"School profile",platform:"Platform dashboard",tenants:"Tenant management"};

export function AppLayout(){
  const [open,setOpen]=useState(false); const navigate=useNavigate(); const location=useLocation();
  const platform=session.isPlatformUser(); const tenant=session.hasTenantContext();
  const page=titles[location.pathname.split("/").filter(Boolean)[0]??"dashboard"]??"Workspace";
  const navClass=({isActive}:{isActive:boolean})=>`group flex items-center gap-3 rounded-xl px-3 py-2.5 text-sm font-medium transition-all ${isActive?"bg-primary text-primary-foreground shadow-sm shadow-primary/20":"text-sidebar-muted hover:bg-white/8 hover:text-white"}`;
  const logout=()=>{session.clear();navigate("/login",{replace:true});};
  return <div className="min-h-screen bg-background text-foreground">
    {open&&<button aria-label="Close navigation overlay" className="fixed inset-0 z-30 bg-slate-950/50 backdrop-blur-sm lg:hidden" onClick={()=>setOpen(false)}/>}
    <aside className={`fixed inset-y-0 left-0 z-40 flex w-[278px] flex-col overflow-hidden border-r border-white/10 bg-sidebar text-white transition-transform duration-300 lg:translate-x-0 ${open?"translate-x-0":"-translate-x-full"}`}>
      <div className="pointer-events-none absolute -left-20 -top-28 h-64 w-64 rounded-full bg-primary/25 blur-3xl"/>
      <Link to={platform?"/platform/dashboard":"/"} className="relative flex h-24 items-center gap-3.5 px-6"><span className="grid h-11 w-11 place-items-center rounded-2xl bg-primary shadow-lg shadow-primary/20"><GraduationCap size={24}/></span><span className="text-xl font-bold tracking-tight">SchoolERP<span className="mt-0.5 block text-[10px] font-semibold uppercase tracking-[.22em] text-sidebar-muted">{platform?"Platform console":"School workspace"}</span></span></Link>
      <button className="absolute right-4 top-5 rounded-lg p-2 text-sidebar-muted hover:bg-white/10 hover:text-white lg:hidden" aria-label="Close navigation" onClick={()=>setOpen(false)}><X size={20}/></button>
      <div className="relative mx-4 mb-5 rounded-2xl border border-white/10 bg-white/5 p-3"><div className="flex items-center gap-3"><span className="grid h-9 w-9 place-items-center rounded-xl bg-white/10 text-sm font-semibold">{platform?"PA":"SO"}</span><div className="min-w-0 flex-1"><p className="truncate text-sm font-semibold">{platform?"Platform Admin":"School Owner"}</p><p className="truncate text-[11px] text-sidebar-muted">{platform?"Global administration":"Current organization"}</p></div><ChevronsUpDown size={15} className="text-sidebar-muted"/></div></div>
      <p className="px-7 pb-2 text-[10px] font-bold uppercase tracking-[.2em] text-sidebar-muted">Main menu</p>
      <nav className="scrollbar-thin flex-1 space-y-1 overflow-y-auto px-4 pb-5">
        {tenant&&schoolItems.filter(x=>session.hasPermission(x.permission)).map(({to,label,icon:Icon})=><NavLink key={to} to={to} onClick={()=>setOpen(false)} className={navClass}><Icon size={18} strokeWidth={1.8}/><span>{label}</span></NavLink>)}
        {platform&&session.hasPermission("Platform.ViewDashboard")&&<NavLink to="/platform/dashboard" onClick={()=>setOpen(false)} className={navClass}><LayoutDashboard size={18}/><span>Platform dashboard</span></NavLink>}
        {platform&&session.hasPermission("Platform.ManageTenants")&&<NavLink to="/platform/tenants" onClick={()=>setOpen(false)} className={navClass}><UsersRound size={18}/><span>Tenants</span></NavLink>}
        <p className="px-3 pb-2 pt-6 text-[10px] font-bold uppercase tracking-[.2em] text-sidebar-muted">Management</p>
        {tenant&&session.hasPermission("School.View")&&<NavLink to="/settings/school" onClick={()=>setOpen(false)} className={navClass}><Settings size={18}/><span>School profile</span></NavLink>}
        {tenant&&session.hasPermission("Audit.View")&&<NavLink to="/audit-logs" onClick={()=>setOpen(false)} className={navClass}><ScrollText size={18}/><span>Audit logs</span></NavLink>}
        {platform&&session.hasPermission("Audit.PlatformView")&&<NavLink to="/platform/audit-logs" onClick={()=>setOpen(false)} className={navClass}><ScrollText size={18}/><span>Platform audit</span></NavLink>}
      </nav>
      <div className="border-t border-white/10 p-4"><button onClick={logout} className="flex w-full items-center gap-3 rounded-xl px-3 py-2.5 text-sm font-medium text-sidebar-muted transition hover:bg-white/10 hover:text-white"><LogOut size={18}/><span>Sign out</span></button></div>
    </aside>
    <div className="min-h-screen lg:ml-[278px]">
      <header className="sticky top-0 z-20 flex h-[76px] items-center justify-between border-b border-border/80 bg-card/85 px-5 backdrop-blur-xl sm:px-7 lg:px-9">
        <div className="flex items-center gap-4"><button aria-label="Open navigation" aria-expanded={open} onClick={()=>setOpen(true)} className="rounded-xl border border-border bg-card p-2.5 shadow-sm lg:hidden"><Menu size={20}/></button><div><p className="text-[11px] font-semibold uppercase tracking-[.16em] text-muted-foreground">{platform?"Platform":"Workspace"}</p><h1 className="mt-0.5 text-lg font-semibold tracking-tight">{page}</h1></div></div>
        <div className="flex items-center gap-2 sm:gap-3"><button className="hidden h-10 items-center gap-2 rounded-xl border border-border bg-background/70 px-3 text-sm text-muted-foreground transition hover:border-primary/30 hover:text-foreground sm:flex"><Search size={17}/><span className="hidden xl:inline">Search workspace</span><kbd className="ml-3 hidden rounded border border-border bg-card px-1.5 py-0.5 text-[10px] xl:inline">Ctrl K</kbd></button><button aria-label="Notifications" className="relative grid h-10 w-10 place-items-center rounded-xl border border-border bg-card text-muted-foreground transition hover:border-primary/30 hover:text-primary"><Bell size={18}/><span className="absolute right-2 top-2 h-1.5 w-1.5 rounded-full bg-orange-500 ring-2 ring-card"/></button><span className="grid h-10 w-10 place-items-center rounded-xl bg-primary/10 text-xs font-bold text-primary">{platform?"PA":"SO"}</span></div>
      </header>
      <main className="mx-auto max-w-[1500px] p-5 sm:p-7 lg:p-9"><Outlet/></main>
    </div>
  </div>;
}
