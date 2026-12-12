const BASE = "https://localhost:7089";

function showStatus(id, message, type="success"){
  const box = document.getElementById(id);
  box.textContent = message;
  box.className = `status-message ${type}`;
}
function setTab(tab){
  document.querySelectorAll(".side-item").forEach(btn => btn.classList.toggle("selected",btn.dataset.tab===tab));
  document.getElementById("searchPanel").classList.toggle("active",tab==="search");
  document.getElementById("donatePanel").classList.toggle("active",tab==="donate");
  document.getElementById("workspace").scrollIntoView({behavior:"smooth",block:"start"});
}
document.querySelectorAll("[data-tab]").forEach(btn=>btn.addEventListener("click",()=>setTab(btn.dataset.tab)));
document.querySelectorAll("[data-open]").forEach(btn=>btn.addEventListener("click",()=>setTab(btn.dataset.open)));
document.querySelectorAll(".nav-link").forEach(link=>link.addEventListener("click",()=>{
  document.querySelectorAll(".nav-link").forEach(item=>item.classList.remove("active"));
  link.classList.add("active");
}));

 
function formatMinutes(m){
  const h = Math.floor(m/60), r = Math.round(m%60);
  return h ? `${h} س ${r} د` : `${r} د`;
}
function escapeHTML(value){
  return String(value).replace(/[&<>"']/g,char=>({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[char]));
}
function renderResults(results){
  const target=document.getElementById("resultsContainer");
  if(!results.length){
    target.innerHTML='<div class="empty-state"><strong>لا يوجد متبرع مناسب حاليًا</strong>جرّبي تغيير العضو أو فصيلة الدم أو المستشفى.</div>';
    return;
  }
  target.innerHTML=`<div class="results-heading"><h4>نتائج البحث</h4><span>${results.length} سجل</span></div>`+
    results.map((item,index)=>{
      const d=item.donor;
       const path = d.pathNames.map((n, i) => {
  const role = d.pathNames.length === 1 ? "نفس المستشفى" : i === 0 ? "انطلاق" : i === d.pathNames.length - 1 ? "وجهة" : "عبور";
  return `${escapeHTML(n)} (${role})`;
    }).join(" ← ");
      return `<article class="donor-result ${index===0?"best":""}" style="animation-delay:${index*.09}s">
      <div class="result-top"><div class="donor-ident"><div class="avatar">${escapeHTML(d.donorName.trim().charAt(0).toUpperCase())}</div><div><b>${escapeHTML(d.donorName)}</b><small>DONOR · RANK #${item.rank}</small></div></div>
      <div class="match-score">${d.hoursRemainingAtArrival}<small>ساعة صلاحية متبقية</small></div>${index===0?'<span class="best-label">الأنسب</span>':""}</div>
      <div class="result-tags"><span class="tag blood">Blood ${escapeHTML(d.bloodType)}</span><span class="tag">${escapeHTML(d.organ)}</span></div>
      <div class="result-meta">
        <div class="meta-box"><small>مكان المتبرع</small><b>${escapeHTML(d.donorHospital)}</b></div>
  
    <div class="meta-box"><small>مسار النقل</small><b>${path}</b></div>
        <div class="meta-box"><small>وقت النقل</small><b>${formatMinutes(d.totalMinutes)}</b></div>
       <div class="meta-box"><small>المسافة</small><b>${d.totalDistance} كم</b></div>
      </div></article>`;}).join("");
}

document.getElementById("searchForm").addEventListener("submit", async event=>{
  event.preventDefault();
  const p=new URLSearchParams({
    organ:document.getElementById("searchOrgan").value,
    bloodType:document.getElementById("searchBloodType").value,
    hospital:document.getElementById("searchHospital").value
  });
  const age=document.getElementById("searchAge").value;
  const weight=document.getElementById("searchWeight").value;
  if(age) p.append("age",age);
  if(weight) p.append("weightKg",weight);
  if(document.getElementById("searchDiabetes").checked) p.append("hasDiabetes","true");

  showStatus("searchStatus","جاري البحث...","success");
  try{
    const res=await fetch(`${BASE}/api/Search?${p}`);
    if(!res.ok) throw new Error("HTTP "+res.status);
    const data=await res.json();
    showStatus("searchStatus","اكتمل البحث. لا تمثل النتائج قرارًا طبيًا.","success");
    renderResults(data.results);
  }catch(e){
    showStatus("searchStatus","تعذّر الاتصال بالخادم، حاولي مرة أخرى.","error");
    document.getElementById("resultsContainer").innerHTML="";
  }
});

document.getElementById("donateForm").addEventListener("submit", async event=>{
  event.preventDefault();
  const body={
    name:document.getElementById("donorName").value.trim(),
    bloodType:document.getElementById("donorBloodType").value,
    organ:document.getElementById("donorOrgan").value,
    hospitalId:Number(document.getElementById("donorHospital").value),
    age:Number(document.getElementById("donorAge").value),
    weightKg:Number(document.getElementById("donorWeight").value)
  };
  try{
    const res=await fetch(`${BASE}/api/Donors`,{
      method:"POST",
      headers:{"Content-Type":"application/json"},
      body:JSON.stringify(body)
    });
    if(!res.ok) throw new Error(await res.text());
    document.getElementById("donateForm").reset();
    showStatus("donateStatus",`تمت إضافة سجل ${body.name} بنجاح.`,"success");
  }catch(e){
    showStatus("donateStatus","تعذّر التسجيل. تأكدي إن الخادم شغال وراجعي البيانات.","error");
  }
});

const observer=new IntersectionObserver(entries=>{
  entries.forEach(entry=>{if(entry.isIntersecting){entry.target.classList.add("visible");observer.unobserve(entry.target);}});
},{threshold:.12});
document.querySelectorAll(".reveal").forEach(el=>observer.observe(el));