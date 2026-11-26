import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { ArrowRight, BookOpenCheck, GraduationCap, ShieldCheck, Sparkles } from "lucide-react";
import { httpClient } from "@/api/httpClient";
import { session } from "@/auth/session";
import type { ApiResponse } from "@/types/api";
import axios from "axios";

const schema=z.object({email:z.string().email("Enter a valid email address"),password:z.string().min(1,"Password is required")});
type Form=z.infer<typeof schema>; type LoginData={accessToken:string;requiresTwoFactor?:boolean};

export function LoginPage(){
  const navigate=useNavigate(); const [error,setError]=useState("");
  const {register,handleSubmit,formState:{errors,isSubmitting}}=useForm<Form>({resolver:zodResolver(schema)});
  const submit=async(values:Form)=>{setError("");try{const login=await httpClient.post<ApiResponse<LoginData>>("/v1/auth/login",values);const token=login.data.data?.accessToken;if(!token||login.data.data?.requiresTwoFactor){setError("Additional authentication is required.");return}localStorage.setItem("schoolerp.accessToken",token);const granted=await httpClient.get<ApiResponse<string[]>>("/v1/auth/me/permissions");const permissions=granted.data.data??[];session.save(token,permissions);navigate(permissions.includes("Platform.ViewDashboard")?"/platform/dashboard":"/");}catch(cause){session.clear();const response=axios.isAxiosError<ApiResponse<unknown>>(cause)?cause.response?.data:undefined;setError(response?.errors?.[0]??"Unable to sign in with those credentials.");}};
  return <div className="grid min-h-screen bg-[#f4f7fb] lg:grid-cols-[1.05fr_.95fr]">
    <aside className="relative hidden overflow-hidden bg-[#102a33] p-12 text-white lg:flex lg:flex-col lg:justify-between xl:p-16">
      <div className="absolute -left-20 -top-20 h-96 w-96 rounded-full bg-primary/20 blur-3xl"/><div className="absolute -bottom-32 -right-24 h-96 w-96 rounded-full bg-cyan-400/10 blur-3xl"/>
      <div className="relative flex items-center gap-3"><span className="grid h-12 w-12 place-items-center rounded-2xl bg-primary shadow-xl shadow-primary/20"><GraduationCap size={27}/></span><span className="text-2xl font-bold">SchoolERP</span></div>
      <div className="relative max-w-xl"><span className="inline-flex items-center gap-2 rounded-full border border-white/10 bg-white/5 px-3 py-1.5 text-xs text-cyan-100"><Sparkles size={14}/> Smarter school operations</span><h1 className="mt-7 text-4xl font-semibold leading-tight tracking-tight xl:text-5xl">Everything your school needs, in one calm workspace.</h1><p className="mt-5 max-w-lg text-base leading-7 text-slate-300">Bring academics, administration, and your school community together with a secure platform built for clarity.</p><div className="mt-10 grid max-w-lg grid-cols-2 gap-4"><div className="rounded-2xl border border-white/10 bg-white/5 p-4"><BookOpenCheck className="text-cyan-300" size={22}/><p className="mt-3 text-sm font-semibold">Academic operations</p><p className="mt-1 text-xs text-slate-400">Structured and simple</p></div><div className="rounded-2xl border border-white/10 bg-white/5 p-4"><ShieldCheck className="text-cyan-300" size={22}/><p className="mt-3 text-sm font-semibold">Secure by design</p><p className="mt-1 text-xs text-slate-400">Role-based access</p></div></div></div>
      <p className="relative text-xs text-slate-500">© {new Date().getFullYear()} SchoolERP. Built for modern education.</p>
    </aside>
    <main className="flex items-center justify-center p-6 sm:p-10"><section className="w-full max-w-md">
      <div className="mb-10 flex items-center gap-3 lg:hidden"><span className="grid h-11 w-11 place-items-center rounded-2xl bg-primary text-white"><GraduationCap size={24}/></span><span className="text-xl font-bold">SchoolERP</span></div>
      <p className="text-xs font-bold uppercase tracking-[.2em] text-primary">Welcome back</p><h2 className="mt-3 text-3xl font-semibold tracking-tight text-slate-900">Sign in to your account</h2><p className="mt-3 text-sm leading-6 text-slate-500">Enter your account details to continue to your workspace.</p>
      <form className="mt-8 space-y-5" onSubmit={handleSubmit(submit)}>
        <label className="block text-sm font-semibold text-slate-700">Email address<input {...register("email")} type="email" autoComplete="username" placeholder="you@school.com" className="mt-2.5 h-12 w-full rounded-xl border border-slate-200 bg-white px-4 font-normal shadow-sm outline-none transition focus:border-primary focus:ring-4 focus:ring-primary/10"/>{errors.email&&<span className="mt-1.5 block text-xs font-normal text-red-600">{errors.email.message}</span>}</label>
        <label className="block text-sm font-semibold text-slate-700">Password<input {...register("password")} type="password" autoComplete="current-password" placeholder="Enter your password" className="mt-2.5 h-12 w-full rounded-xl border border-slate-200 bg-white px-4 font-normal shadow-sm outline-none transition focus:border-primary focus:ring-4 focus:ring-primary/10"/>{errors.password&&<span className="mt-1.5 block text-xs font-normal text-red-600">{errors.password.message}</span>}</label>
        <button disabled={isSubmitting} className="flex h-12 w-full items-center justify-center gap-2 rounded-xl bg-primary px-4 text-sm font-semibold text-white shadow-lg shadow-primary/20 transition hover:-translate-y-0.5 hover:brightness-105 disabled:translate-y-0 disabled:opacity-60">{isSubmitting?"Signing in…":<>Sign in <ArrowRight size={17}/></>}</button>
        {error&&<p role="alert" className="rounded-xl border border-red-200 bg-red-50 p-3 text-sm text-red-700">{error}</p>}
      </form><p className="mt-8 text-center text-xs leading-5 text-slate-400">Having trouble signing in? Contact your school administrator.</p>
    </section></main>
  </div>;
}
