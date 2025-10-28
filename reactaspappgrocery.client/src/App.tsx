import { useEffect, useState } from 'react';
import './App.css';

import AdminSiteView from './adminSite/adminSiteView';
import AdminHeader from './headers/adminHeader';

function App() {

    return (
        <>
            <AdminHeader />
            <br/>
            <AdminSiteView />
        </>

    );

}

export default App;